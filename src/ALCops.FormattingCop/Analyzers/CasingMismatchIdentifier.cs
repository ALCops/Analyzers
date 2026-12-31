using System.Collections;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.FormattingCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class CasingMismatchIdentifier : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.CasingMismatch);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSymbolAction(
            AnalyzeDeclarations,
                EnumProvider.SymbolKind.Codeunit,
                EnumProvider.SymbolKind.ControlAddIn,
                EnumProvider.SymbolKind.Entitlement,
                EnumProvider.SymbolKind.Enum,
                EnumProvider.SymbolKind.EnumExtension,
                EnumProvider.SymbolKind.Interface,
                EnumProvider.SymbolKind.Page,
                EnumProvider.SymbolKind.PageCustomization,
                EnumProvider.SymbolKind.PageExtension,
                EnumProvider.SymbolKind.PermissionSet,
                EnumProvider.SymbolKind.PermissionSetExtension,
                EnumProvider.SymbolKind.Profile,
                EnumProvider.SymbolKind.ProfileExtension,
                EnumProvider.SymbolKind.Query,
                EnumProvider.SymbolKind.Report,
                EnumProvider.SymbolKind.ReportExtension,
                EnumProvider.SymbolKind.Table,
                EnumProvider.SymbolKind.TableExtension,
                EnumProvider.SymbolKind.XmlPort);

    /// <summary>
    /// Entry point: walks the syntax tree for one AL object declaration, collects nodes
    /// that need batched semantic resolution, then resolves them.
    /// </summary>
    private void AnalyzeDeclarations(SymbolAnalysisContext ctx)
    {
        var root = ctx.Symbol.DeclaringSyntaxReference?.GetSyntax(ctx.CancellationToken);
        if (root is null)
            return;

        var semanticModel = ctx.Compilation.GetSemanticModel(root.SyntaxTree);
        var identifiers = new List<(IdentifierNameSyntax Node, SyntaxNode? Scope)>();
        var qualifiedNames = new List<(QualifiedNameSyntax Node, SyntaxNode? Scope)>();
        var triggers = new List<TriggerDeclarationSyntax>();
        var objectReferences = new List<(string? Kind, IdentifierNameSyntax Node)>();
        var qualifiedObjectReferences = new List<(string? TypeName, QualifiedNameSyntax Node)>();
        var interfaceExtends = new List<CodeExpressionSyntax>();

        WalkNode(ctx, root, identifiers, qualifiedNames, triggers, objectReferences, qualifiedObjectReferences, interfaceExtends,
            skipChildIdentifiers: _skipIdentifierParentKinds.Contains(root.Kind));

        ResolveIdentifiers(ctx, semanticModel, identifiers);
        ResolveQualifiedNames(ctx, semanticModel, qualifiedNames);
        ResolveTriggers(ctx, semanticModel, triggers);
        ResolveObjectReferences(ctx, semanticModel, objectReferences);
        ResolveQualifiedObjectReferences(ctx, semanticModel, qualifiedObjectReferences);
        ResolveInterfaceExtends(ctx, interfaceExtends);
    }

    #region Tree Walk

    /// <summary>
    /// Iteratively walks the syntax tree using an explicit stack (avoids StackOverflowException
    /// on deeply nested trees such as long concatenation chains). Handles dictionary-resolvable
    /// cases inline, collecting nodes that require batched semantic resolution.
    /// </summary>
    private static void WalkNode(
        SymbolAnalysisContext ctx,
        SyntaxNode root,
        List<(IdentifierNameSyntax Node, SyntaxNode? Scope)> identifiers,
        List<(QualifiedNameSyntax Node, SyntaxNode? Scope)> qualifiedNames,
        List<TriggerDeclarationSyntax> triggers,
        List<(string? Kind, IdentifierNameSyntax Node)> objectReferences,
        List<(string? TypeName, QualifiedNameSyntax Node)> qualifiedObjectReferences,
        List<CodeExpressionSyntax> interfaceExtends,
        bool skipChildIdentifiers)
    {
        var stack = new Stack<(SyntaxNode node, bool skipIds, SyntaxNode? scope)>();
        stack.Push((root, skipChildIdentifiers, null));

        while (stack.Count > 0)
        {
            var (node, currentSkipIds, currentScope) = stack.Pop();

            foreach (var child in node.ChildNodes())
            {
                ctx.CancellationToken.ThrowIfCancellationRequested();

                var kind = child.Kind;

                if (kind == EnumProvider.SyntaxKind.ObjectId ||
                    kind == EnumProvider.SyntaxKind.LiteralAttributeArgument ||
                    kind == EnumProvider.SyntaxKind.LiteralExpression)
                {
                    continue;
                }

                // --- Data types: NavTypeKind dictionary ---

                if (child is SubtypedDataTypeSyntax subtyped)
                {
                    if (subtyped.Subtype.Kind == EnumProvider.SyntaxKind.ObjectReference)
                    {
                        CompareAgainstDictionary(ctx, subtyped.TypeName, _navTypeKindDictionary);
                        if (subtyped.Subtype.Identifier is IdentifierNameSyntax subtypeName)
                            objectReferences.Add((subtyped.TypeName.ValueText, subtypeName));
                        else if (subtyped.Subtype.Identifier is QualifiedNameSyntax qualifiedSubtypeName)
                            qualifiedObjectReferences.Add((subtyped.TypeName.ValueText, qualifiedSubtypeName));
                    }
                    continue;
                }

                if (child is DataTypeSyntax dataType)
                {
                    CompareAgainstDictionary(ctx, dataType.TypeName, _navTypeKindDictionary);
                    if (kind == EnumProvider.SyntaxKind.EnumDataType ||
                        kind == EnumProvider.SyntaxKind.LabelDataType ||
                        kind == EnumProvider.SyntaxKind.GenericDataType)
                    {
                        stack.Push((child, false, currentScope));
                    }

                    continue;
                }

                // --- Properties: dictionary-based resolution ---

                if (child is PropertySyntax prop)
                {
                    HandleProperty(ctx, prop, identifiers, qualifiedNames, triggers, stack, currentScope);
                    continue;
                }

                if (child is PropertyNameSyntax propName)
                {
                    ResolvePropertyName(ctx, propName);
                    continue;
                }

                // --- Attributes: AttributeKind dictionary ---

                if (child is MemberAttributeSyntax)
                {
                    foreach (var attrChild in child.ChildNodes())
                    {
                        if (attrChild is IdentifierNameSyntax attrName)
                            CompareAgainstDictionary(ctx, attrName.Identifier, EnumProvider.AttributeKind.CanonicalNames);
                        else
                            stack.Push((attrChild, false, currentScope));
                    }
                    continue;
                }

                // --- Label sub-properties (Comment, Locked, MaxLength) ---

                if (child is IdentifierEqualsLiteralSyntax idEqualsLit)
                {
                    CompareAgainstDictionary(ctx, idEqualsLit.Identifier, _labelPropertyDictionary);
                    continue;
                }

                // --- Page areas: AreaKind / ActionAreaKind dictionaries ---

                if (kind == EnumProvider.SyntaxKind.PageArea)
                {
                    AnalyzeChildNodeIdentifiers(ctx, child, EnumProvider.AreaKind.CanonicalNames);
                    stack.Push((child, false, currentScope));
                    continue;
                }

                if (kind == EnumProvider.SyntaxKind.PageActionArea)
                {
                    AnalyzeChildNodeIdentifiers(ctx, child, EnumProvider.ActionAreaKind.CanonicalNames);
                    stack.Push((child, false, currentScope));
                    continue;
                }

                // --- Nodes collected for batched semantic resolution ---

                if (child is TriggerDeclarationSyntax trigger)
                {
                    triggers.Add(trigger);
                    stack.Push((child, true, child));
                    continue;
                }

                if (child is QualifiedNameSyntax qname)
                {
                    qualifiedNames.Add((qname, currentScope));
                    continue;
                }

                // --- Structural nodes with specific child handling ---

                if (child is FieldGroupSyntax)
                {
                    var children = child.ChildNodes().ToArray();
                    int start = (children.Length > 0 && children[0] is IdentifierNameSyntax) ? 1 : 0;
                    for (int i = start; i < children.Length; i++)
                        EnqueueNode(children[i], identifiers, qualifiedNames, stack, currentScope);
                    continue;
                }

                if (child is KeySyntax keySyntax)
                {
                    foreach (var field in keySyntax.Fields)
                        EnqueueNode(field, identifiers, qualifiedNames, stack, currentScope);
                    continue;
                }

                // --- Extends list of an interface ---

                if (child is ObjectNameReferenceSyntax { Parent: InterfaceSyntax } extendedInterface)
                {
                    interfaceExtends.Add(extendedInterface.Identifier);
                    continue;
                }

                // --- Object names in enum data types, implements, usercontrol, extends and permission set lists ---

                if (GetReferencedObjectName(child) is IdentifierNameSyntax objectName)
                {
                    objectReferences.Add((child.Parent.Kind.ToString(), objectName));
                    continue;
                }

                // --- Identifiers: collect for batched semantic resolution ---

                if (child is IdentifierNameSyntax idName)
                {
                    if (!currentSkipIds && ShouldCollectIdentifier(idName))
                        identifiers.Add((idName, currentScope));
                    continue;
                }

                // --- Default: walk child nodes via the stack ---

                if (IsEmptyList(child))
                    continue;

                bool skipIds = _skipIdentifierParentKinds.Contains(kind);
                // Method declarations introduce a new scope
                var childScope = kind == EnumProvider.SyntaxKind.MethodDeclaration ? child : currentScope;
                stack.Push((child, skipIds, childScope));
            }
        }
    }

    /// <summary>
    /// Enqueues a single node: collects it if it's an identifier or qualified name,
    /// otherwise pushes it onto the walk stack for further processing.
    /// </summary>
    private static void EnqueueNode(
        SyntaxNode node,
        List<(IdentifierNameSyntax Node, SyntaxNode? Scope)> identifiers,
        List<(QualifiedNameSyntax Node, SyntaxNode? Scope)> qualifiedNames,
        Stack<(SyntaxNode node, bool skipIds, SyntaxNode? scope)> stack,
        SyntaxNode? currentScope)
    {
        if (node is IdentifierNameSyntax idName)
        {
            if (ShouldCollectIdentifier(idName))
                identifiers.Add((idName, currentScope));
        }
        else if (node is QualifiedNameSyntax qname)
        {
            qualifiedNames.Add((qname, currentScope));
        }
        else
        {
            stack.Push((node, false, currentScope));
        }
    }

    // An attribute argument (the event name of an EventSubscriber) is not an object: its meaning depends on
    // the attribute it is in, so it stays with the scoped identifiers.
    private static CodeExpressionSyntax? GetReferencedObjectName(SyntaxNode node) =>
        node switch
        {
            ObjectNameReferenceSyntax { Parent: not IdentifierAttributeArgumentSyntax } reference => reference.Identifier,
            ObjectNameOrIdSyntax { Parent: ApplicationObjectExtensionSyntax } target => target.Identifier,
            _ => null
        };

    private static bool ShouldCollectIdentifier(IdentifierNameSyntax idName)
    {
        var parentKind = idName.Parent?.Kind;

        if (parentKind == EnumProvider.SyntaxKind.PageSystemPart)
            return false;

        if (parentKind == EnumProvider.SyntaxKind.PragmaWarningDirectiveTrivia)
            return false;

        if (idName.Parent?.Parent is PermissionSyntax permissionSyntax &&
            permissionSyntax.ObjectType.Kind == EnumProvider.SyntaxKind.SystemKeyword)
        {
            return false;
        }

        return !IsDeclarationName(idName);
    }

    // The name of a page control, an action, a view on a page or an xmlport node is a declaration: it can only
    // match itself, and in a group it would be compared to an equally spelled expression (`field(quantity; quantity)`).
    private static bool IsDeclarationName(IdentifierNameSyntax idName) =>
        idName.Parent switch
        {
            ControlBaseSyntax control => control.Name == idName,
            ActionBaseSyntax action => action.Name == idName,
            PageViewSyntax view => view.Name == idName,
            XmlPortNodeSyntax node => node.Name == idName,
            // Older SDKs have no analysis views. The name is the only identifier directly under the node.
            var parent => EnumProvider.SyntaxKind.PageAnalysisView != default
                && parent?.Kind == EnumProvider.SyntaxKind.PageAnalysisView
        };

    private static bool IsEmptyList(SyntaxNode node) =>
        node switch
        {
            ArgumentListSyntax argList => argList.Arguments.Count == 0,
            AttributeArgumentListSyntax attrList => attrList.Arguments.Count == 0,
            FieldGroupListSyntax fldGrpList => fldGrpList.FieldGroups.Count == 0,
            FieldGroupExtensionListSyntax fldGrpExtList => fldGrpExtList.Changes.Count == 0,
            FieldListSyntax fldList => fldList.Fields.Count == 0,
            FieldExtensionListSyntax fldExtList => fldExtList.Fields.Count == 0,
            KeyListSyntax keyList => keyList.Keys.Count == 0,
            PageActionListSyntax pageActList => pageActList.Areas.Count == 0,
            PageActionAreaSyntax pageActArea => pageActArea.Actions.Count == 0,
            PageExtensionActionListSyntax pageExtActList => pageExtActList.Changes.Count == 0,
            PageViewListSyntax pageViewList => pageViewList.Views.Count == 0,
            PageExtensionViewListSyntax pageExtViewList => pageExtViewList.Changes.Count == 0,
            // COMPAT: PageAnalysisViewListSyntax/PageExtensionAnalysisViewListSyntax only exist in net10.0+ SDK.
            // Use SyntaxKind matching + ChildNodes() to avoid compile-time dependency.
            _ when node.Kind == EnumProvider.SyntaxKind.PageAnalysisViewList
                || node.Kind == EnumProvider.SyntaxKind.PageExtensionAnalysisViewList
                => !node.ChildNodes().Any(),
            ParameterListSyntax paramList => paramList.Parameters.Count == 0,
            PropertyListSyntax propList => propList.Properties.Count == 0,
            _ => false
        };

    #endregion

    #region Inline Resolution

    /// <summary>
    /// Handles property syntax: resolves the property name and enum property value
    /// via dictionary lookups, and walks non-trivial property value children.
    /// </summary>
    private static void HandleProperty(
        SymbolAnalysisContext ctx,
        PropertySyntax prop,
        List<(IdentifierNameSyntax Node, SyntaxNode? Scope)> identifiers,
        List<(QualifiedNameSyntax Node, SyntaxNode? Scope)> qualifiedNames,
        List<TriggerDeclarationSyntax> triggers,
        Stack<(SyntaxNode node, bool skipIds, SyntaxNode? scope)> stack,
        SyntaxNode? currentScope)
    {
        ResolvePropertyName(ctx, prop.Name);

        switch (prop.Value)
        {
            case EnumPropertyValueSyntax enumVal:
                ResolveEnumPropertyValue(ctx, prop, enumVal);
                break;

            case CommaSeparatedPropertyValueSyntax when
                 prop.Name.Identifier.ValueText.IsSameName("ApplicationArea"):
            case CommaSeparatedIdentifierOrLiteralPropertyValueSyntax when
                 prop.Name.Identifier.ValueText.IsSameName("ValuesAllowed"):
            case ImagePropertyValueSyntax:
            case StringPropertyValueSyntax:
            case OptionValuePropertyValueSyntax:
            case OptionValuesPropertyValueSyntax:
                break;

            default:
                foreach (var propChild in prop.ChildNodes())
                {
                    if (propChild is not PropertyNameSyntax)
                        stack.Push((propChild, false, currentScope));
                }
                break;
        }
    }

    /// <summary>
    /// Resolves property name casing via PropertyKind.CanonicalNames dictionary lookup.
    /// Property names are a closed set defined by the SDK, so no semantic model call is needed.
    /// </summary>
    private static void ResolvePropertyName(SymbolAnalysisContext ctx, PropertyNameSyntax propName)
    {
        CompareAgainstDictionary(ctx, propName.Identifier, EnumProvider.PropertyKind.CanonicalNames);
    }

    /// <summary>
    /// Resolves enum property value casing. Derives PropertyKind from the property name string
    /// and looks up the dynamically-discovered canonical names for value comparison.
    /// </summary>
    private static void ResolveEnumPropertyValue(
        SymbolAnalysisContext ctx,
        PropertySyntax prop,
        EnumPropertyValueSyntax enumVal)
    {
        var propName = prop.Name.Identifier.ValueText;
        if (string.IsNullOrEmpty(propName))
            return;

        if (_enumPropertyValuesByName.Value.TryGetValue(propName, out var dict))
            CompareAgainstDictionary(ctx, enumVal.Value.Identifier, dict);
    }

    private static void AnalyzeChildNodeIdentifiers(
        SymbolAnalysisContext ctx,
        SyntaxNode node,
        Lazy<ImmutableDictionary<string, string>> lookupDictionary)
    {
        foreach (var child in node.ChildNodes())
        {
            if (child is IdentifierNameSyntax idName)
                CompareAgainstDictionary(ctx, idName.Identifier, lookupDictionary);
        }
    }

    #endregion

    #region Batched Semantic Resolution

    private static void ResolveIdentifiers(
        SymbolAnalysisContext ctx,
        SemanticModel semanticModel,
        List<(IdentifierNameSyntax Node, SyntaxNode? Scope)> identifiers)
    {
        var groupNodes = identifiers
            .ToLookup(item => (GetIdentifierRole(item.Node, item.Scope), item.Node.Identifier.ValueText, item.Scope));

        foreach (var groupNode in groupNodes)
        {
            IdentifierNameSyntax? representative = null;
            foreach (var item in groupNode)
            {
                if (representative is null || item.Node.Position > representative.Position)
                    representative = item.Node;
            }

            if (representative is null)
                continue;

            // A property-style setter call (Proc := Value) has no symbol on its target name.
            var symbol = semanticModel.GetSymbolInfo(representative, ctx.CancellationToken).Symbol
                ?? semanticModel.GetMethodInvokedByAssignmentSyntax(representative, ctx.CancellationToken);

            // A name in a filter is alone in its group. The keyword of `Database::` can still be known by its text.
            if (IsMisresolvedFilter(symbol, representative))
                symbol = null;

            // `continue` is lexed as an identifier, never as a keyword. A bare `continue;` that binds to no
            // symbol is the loop statement (Binder.MatchesAmbiguousKeyword); its canonical text is the keyword's.
            // A variable named Continue in scope wins, as in the compiler.
            var canonical = symbol?.Name
                ?? GetContinueStatementText(representative)
                ?? GetOptionAccessText(semanticModel, representative, ctx.CancellationToken);
            if (canonical is null)
                continue;

            foreach (var item in groupNode)
            {
                ctx.CancellationToken.ThrowIfCancellationRequested();

                if (!IsMisresolvedToInterface(symbol, item.Node))
                    CompareIdentifier(ctx, item.Node.Identifier, canonical);
            }
        }
    }

    // GetSymbolInfo looks up a control add-in by name before the enum or interface that an
    // ObjectNameReference refers to. Only the target of a usercontrol can really be a control add-in.
    private static bool IsMisresolvedToControlAddIn(ISymbol? symbol, NameSyntax reference) =>
        symbol?.Kind == EnumProvider.SymbolKind.ControlAddIn
        && reference.Parent is ObjectNameReferenceSyntax { Parent: not PageUserControlSyntax };

    // In `Implementation = IFoo = MyCodeunit` GetSymbolInfo looks both sides up as an interface before a codeunit.
    // Only the left side can really be an interface.
    private static bool IsMisresolvedToInterface(ISymbol? symbol, NameSyntax reference) =>
        symbol?.Kind == EnumProvider.SymbolKind.Interface
        && reference.Parent is IdentifierEqualsIdentifierSyntax implementation
        && implementation.RightIdentifier == reference;

    // On older SDKs GetSymbolInfo looks up every name in a TableRelation or CalcFormula as a namespace or table
    // before it consults the bound filter. The names in a filter are fields and values, never objects, apart from
    // the object after `::` and the enum before it. An enum is never the result of that lookup.
    private static bool IsMisresolvedFilter(ISymbol? symbol, IdentifierNameSyntax reference) =>
        symbol is IObjectTypeSymbol or INamespaceSymbol
        && symbol.Kind != EnumProvider.SymbolKind.Enum
        && GetOptionAccessOfName(reference) is null
        && reference.FirstAncestorOrSelf<TableFilterExpressionSyntax>() is not null;

    // Mirrors Binder.MatchesAmbiguousKeyword: an IdentifierName directly under an ExpressionStatement whose
    // text is the ContinueKeyword text. EnumProvider resolves the kind to None on SDKs without it and
    // SyntaxFacts.GetText returns string.Empty for None, hence both guards.
    private static string? GetContinueStatementText(IdentifierNameSyntax identifier)
    {
        var continueKeyword = EnumProvider.SyntaxKind.ContinueKeyword;
        if (continueKeyword == default
            || identifier.Parent?.Kind != EnumProvider.SyntaxKind.ExpressionStatement)
        {
            return null;
        }

        var text = SyntaxFacts.GetText(continueKeyword);
        return !string.IsNullOrEmpty(text) && identifier.Identifier.ValueText.IsSameName(text) ? text : null;
    }

    // In a filter, GetSymbolInfo has no symbol for the keyword before `::` (`const(Database::Customer)`). In the
    // attribute of a variable it has none for either side, only one for the whole argument, named after the value.
    private static string? GetOptionAccessText(
        SemanticModel semanticModel, IdentifierNameSyntax identifier, CancellationToken cancellationToken)
    {
        var text = identifier.Identifier.ValueText?.UnquoteIdentifier();
        if (string.IsNullOrEmpty(text) || identifier.Parent is not OptionAccessExpressionSyntax optionAccess)
            return null;

        var isAttributeArgument = optionAccess.Parent is OptionAccessAttributeArgumentSyntax;

        if (optionAccess.Expression == identifier)
        {
            return _symbolKindDictionary.Value.TryGetValue(text, out var keyword)
                || (isAttributeArgument && _navTypeKindDictionary.Value.TryGetValue(text, out keyword))
                    ? keyword
                    : null;
        }

        var value = isAttributeArgument
            ? semanticModel.GetSymbolInfo(optionAccess, cancellationToken).Symbol?.Name
            : null;

        return value.IsSameName(text) ? value : null;
    }

    // The option access in which the reference is the name after `::`.
    private static OptionAccessExpressionSyntax? GetOptionAccessOfName(NameSyntax reference) =>
        reference.Parent is OptionAccessExpressionSyntax optionAccess && optionAccess.Name == reference
            ? optionAccess
            : null;

    private static void ResolveQualifiedNames(
        SymbolAnalysisContext ctx,
        SemanticModel semanticModel,
        List<(QualifiedNameSyntax Node, SyntaxNode? Scope)> qualifiedNames)
    {
        var groupNodes = qualifiedNames
            .ToLookup(item => (Text: $"{GetReferenceRole(item.Node)} {item.Node}", item.Scope),
                      new ScopedTextComparer(StringComparer.OrdinalIgnoreCase));

        foreach (var groupNode in groupNodes)
        {
            QualifiedNameSyntax? representative = null;
            foreach (var item in groupNode)
            {
                if (representative is null || item.Node.Position > representative.Position)
                    representative = item.Node;
            }

            if (representative is null)
                continue;

            var isOptionAccessName = GetOptionAccessOfName(representative) is not null;
            var symbol = isOptionAccessName
                ? null
                : semanticModel.GetSymbolInfo(representative, ctx.CancellationToken).Symbol;

            var nameParts = isOptionAccessName
                ? GetOptionAccessNameParts(semanticModel, representative, ctx.CancellationToken)
                : symbol is null ? null : GetQualifiedNameParts(symbol);

            if (nameParts is null)
                continue;

            foreach (var item in groupNode)
            {
                if (!IsMisresolvedToControlAddIn(symbol, item.Node) && !IsMisresolvedToInterface(symbol, item.Node))
                    CompareNameParts(ctx, item.Node, nameParts);
            }
        }
    }

    // Only a reference whose position decides what it names gets a role: a property value, an object reference
    // (page part, table element), an attribute argument, the name after a dot, which the receiver decides
    // (`Customer.Name` and `Vendor.Name`), and a bare argument of a call. All other identifiers share the empty
    // role, so they still need one semantic call per spelling in a method body. Properties are never inside a scope.
    // A bare argument is keyed by its call and its place in it: the binder looks up the field argument of a record
    // method in the table of the receiver (`Customer.SetRange(Name)`), before any variable with that name, while
    // the other arguments (`Customer.SetRange(Name, Name)`) are looked up in the method.
    // Outside a method, the data item around a name decides which table its field is in (`CalcFields = Amount`,
    // `column(Total; Amount * 2)`), so it is part of the role.
    // A name in a filter or link is keyed by its position, because every filter, and either side of a condition
    // (`where(Code = field(Code))`), can name the field of another table. Such a name rarely repeats in a filter.
    // The names on either side of `::` are keyed by their position too: the receiver decides which field is before
    // it (`First.Kind::Open` and `Second.kind::Open`), and the left side which value or object is after it.
    private static string GetIdentifierRole(IdentifierNameSyntax identifier, SyntaxNode? scope)
    {
        if (IsFilterOrLink(identifier.Parent) || IsFilterOrLink(identifier.Parent?.Parent)
            || identifier.Parent is OptionAccessExpressionSyntax
            || (identifier.Parent is MemberAccessExpressionSyntax { Parent: OptionAccessExpressionSyntax } member
                && member.Name == identifier))
        {
            return $"position {identifier.Position}";
        }

        var role = string.Empty;
        if (identifier.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == identifier)
        {
            role = $"member {memberAccess.Expression}";
        }
        else if (identifier.Parent is ObjectNameOrIdSyntax or ObjectNameReferenceSyntax
            || (scope is null && identifier.FirstAncestorOrSelf<PropertySyntax>() is not null))
        {
            role = GetReferenceRole(identifier);
        }
        else if (identifier.Parent is ArgumentListSyntax { Parent: InvocationExpressionSyntax invocation } arguments)
        {
            role = $"argument {arguments.Arguments.IndexOf(identifier)} {invocation.Expression}";
        }

        return scope is null ? $"{role} {GetDataItem(identifier)?.Position}" : role;
    }

    // The `add` and `modify` blocks of a report extension stand for the data item they name.
    private static SyntaxNode? GetDataItem(SyntaxNode node) =>
        node.FirstAncestorOrSelf<SyntaxNode>(
            ancestor => ancestor is ReportDataItemSyntax or QueryDataItemSyntax or XmlPortTableElementSyntax
                or ReportExtensionDataSetAddColumnSyntax or ReportExtensionDataSetModifySyntax);

    private static bool IsFilterOrLink(SyntaxNode? node) =>
        node is PropertyExpressionSyntax or QueryDataItemLinkExpressionSyntax;

    // Equal text refers to different symbols in different positions: `Enum Ns.Item` and `TableRelation = Ns.Item`,
    // `SourceTable = Ns.Item` and `CardPageId = Ns.Item`, `exist(Ns.Item)` and `lookup(Ns.Item)` (a table and a
    // field), `RunObject = page Ns.Item` and `codeunit Ns.Item`. The leading token is the object type in the last
    // form, and part of the name or a fixed keyword otherwise. After `::` the left side decides (`Page::Ns.Item`),
    // and such a name rarely repeats, so it is keyed by its position.
    private static string GetReferenceRole(NameSyntax reference)
    {
        if (GetOptionAccessOfName(reference) is not null)
            return $"position {reference.Position}";

        var owner = reference.Parent?.Parent;
        return $"{reference.Parent?.Kind} {owner?.Kind} {owner?.GetFirstToken().ValueText} {reference.FirstAncestorOrSelf<PropertySyntax>()?.Name}";
    }

    // The declared spelling of a reference: the namespace parts, the object name and, for a member, its name.
    // The symbol decides the shape, because `A.B` is either an object in a namespace or a field in a table.
    private static string[]? GetQualifiedNameParts(ISymbol symbol)
    {
        if (symbol is IObjectTypeSymbol)
            return [.. GetNamespaceParts(symbol), symbol.Name];

        var container = symbol.ContainingSymbol is ITableExtensionTypeSymbol tableExtension
            ? tableExtension.Target
            : symbol.ContainingSymbol;

        return container is IObjectTypeSymbol
            ? [.. GetNamespaceParts(container), container.Name, symbol.Name]
            : null;
    }

    // The declared spelling of a qualified name after `::`: an object in a namespace, or a method without
    // parentheses after an enum or a value (`Enum::MyEnum.Names`, `MyEnum::MyValue.AsInteger`).
    private static string[]? GetOptionAccessNameParts(
        SemanticModel semanticModel, QualifiedNameSyntax name, CancellationToken cancellationToken)
    {
        // Before SDK 16 the binder ignores the method after a value: the whole name gives the value, and the
        // separate parts resolve to whatever else has that name. An empty part is not compared.
        if (semanticModel.GetSymbolInfo(name, cancellationToken).Symbol is ISymbol value and not IObjectTypeSymbol)
            return [value.Name, string.Empty];

        // The whole name has no symbol for most object kinds, the last part does.
        if (semanticModel.GetSymbolInfo(name.Right, cancellationToken).Symbol is not ISymbol symbol)
            return null;

        // On older SDKs the lookup of a namespace or table (see IsMisresolvedFilter) also comes before the bound
        // object. Only `Database::` refers to a table.
        if (symbol is INamespaceSymbol
            || (symbol.Kind == EnumProvider.SymbolKind.Table
                && name.Parent is OptionAccessExpressionSyntax { Expression: IdentifierNameSyntax keyword }
                && !keyword.Identifier.ValueText.IsSameName("Database")))
        {
            return null;
        }

        return GetQualifiedNameParts(symbol)
            ?? (semanticModel.GetSymbolInfo(name.Left, cancellationToken).Symbol is ISymbol receiver
                ? [.. GetNamespaceParts(receiver), receiver.Name, symbol.Name]
                : null);
    }

    private static string[] GetNamespaceParts(ISymbol symbol) =>
        symbol.GetContainingNamespaceQualifiedNameWithReflection()?.Split('.') ?? [];

    private static void ResolveTriggers(
        SymbolAnalysisContext ctx,
        SemanticModel semanticModel,
        List<TriggerDeclarationSyntax> triggers)
    {
        foreach (var trigger in triggers)
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            var symbol = semanticModel.GetDeclaredSymbol(trigger, ctx.CancellationToken);
            if (symbol is null)
                continue;

            CompareIdentifier(ctx, trigger.Name.Identifier, symbol.Name);
        }
    }

    private static void ResolveObjectReferences(
        SymbolAnalysisContext ctx,
        SemanticModel semanticModel,
        List<(string? Kind, IdentifierNameSyntax Node)> objectReferences)
    {
        var groups = objectReferences
            .ToLookup(item => (item.Kind, item.Node.Identifier.ValueText));

        foreach (var group in groups)
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            IdentifierNameSyntax? representative = null;
            foreach (var item in group)
            {
                if (representative is null || item.Node.Position > representative.Position)
                    representative = item.Node;
            }

            if (representative is null)
                continue;

            if (semanticModel.GetSymbolInfo(representative, ctx.CancellationToken).Symbol is not ISymbol symbol
                || IsMisresolvedToControlAddIn(symbol, representative))
            {
                continue;
            }

            foreach (var item in group)
                CompareIdentifier(ctx, item.Node.Identifier, symbol.Name);
        }
    }

    private static void ResolveQualifiedObjectReferences(
        SymbolAnalysisContext ctx,
        SemanticModel semanticModel,
        List<(string? TypeName, QualifiedNameSyntax Node)> qualifiedObjectReferences)
    {
        var groups = qualifiedObjectReferences
            .ToLookup(item => (item.TypeName, item.Node.ToString()));

        foreach (var group in groups)
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            QualifiedNameSyntax? representative = null;
            foreach (var item in group)
            {
                if (representative is null || item.Node.Position > representative.Position)
                    representative = item.Node;
            }

            if (representative is null)
                continue;

            if (semanticModel.GetSymbolInfo(representative, ctx.CancellationToken).Symbol is not ISymbol symbol)
                continue;

            var nameParts = GetQualifiedNameParts(symbol);
            if (nameParts is null)
                continue;

            foreach (var item in group)
                CompareNameParts(ctx, item.Node, nameParts);
        }
    }

    // GetSymbolInfo has no symbol for an entry in the extends list of an interface. The interface symbol has the
    // interfaces its entries resolved to, but not the unresolved ones, so an entry is matched by name, not by index.
    // A namespace qualifier is always complete. Interfaces of different apps can share a name: an
    // unqualified entry is then only compared when they all spell it the same.
    private static void ResolveInterfaceExtends(SymbolAnalysisContext ctx, List<CodeExpressionSyntax> interfaceExtends)
    {
        if (interfaceExtends.Count == 0 || ctx.Symbol is not IInterfaceTypeSymbol interfaceSymbol)
            return;

        var extendedInterfaces = interfaceSymbol.GetExtendedInterfacesWithReflection();

        foreach (var entry in interfaceExtends)
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            if (entry is not NameSyntax reference)
                continue;

            var qualifiedName = reference as QualifiedNameSyntax;
            var name = (qualifiedName?.Right ?? reference as IdentifierNameSyntax)?.Identifier.ValueText?.UnquoteIdentifier();

            var spellings = extendedInterfaces
                .Where(candidate => candidate.Name.IsSameName(name)
                    && (qualifiedName is null || IsNamespaceOf(candidate, qualifiedName.Left)))
                .Select(candidate => qualifiedName is null ? [candidate.Name] : GetQualifiedNameParts(candidate) ?? [])
                .ToArray();

            if (spellings.Length > 0 && spellings.All(spelling => spelling.SequenceEqual(spellings[0])))
                CompareNameParts(ctx, reference, spellings[0]);
        }
    }

    // Compares part by part: the text of the qualifier can hold quotes, line breaks and comments.
    private static bool IsNamespaceOf(ISymbol symbol, NameSyntax qualifier)
    {
        var namespaceParts = GetNamespaceParts(symbol);
        var current = qualifier;

        for (var index = namespaceParts.Length - 1; index > 0; index--)
        {
            if (current is not QualifiedNameSyntax qualified || !IsSamePart(qualified.Right, namespaceParts[index]))
                return false;

            current = qualified.Left;
        }

        return namespaceParts.Length > 0
            && current is IdentifierNameSyntax first
            && IsSamePart(first, namespaceParts[0]);

        static bool IsSamePart(SimpleNameSyntax part, string declared) =>
            part.Identifier.ValueText?.UnquoteIdentifier().IsSameName(declared) == true;
    }

    // Right-aligned: the reference's parts are matched against the tail of the declared
    // parts, so a shorter reference never walks past its own leftmost part.
    private static void CompareNameParts(SymbolAnalysisContext ctx, NameSyntax reference, string[] nameParts)
    {
        var current = reference;

        for (var index = nameParts.Length - 1; index >= 0; index--)
        {
            if (current is not QualifiedNameSyntax qualified)
            {
                if (current is IdentifierNameSyntax identifier)
                    CompareIdentifier(ctx, identifier.Identifier, nameParts[index]);

                break;
            }

            CompareIdentifier(ctx, qualified.Right.Identifier, nameParts[index]);
            current = qualified.Left;
        }
    }

    #endregion

    #region Comparison and Reporting

    private static void CompareIdentifier(SymbolAnalysisContext ctx, SyntaxToken identifier, string? canonical)
    {
        string? tokenText = identifier.ValueText?.UnquoteIdentifier();
        ReportIfCasingMismatch(ctx, identifier, tokenText, canonical);
    }

    private static void ReportIfCasingMismatch(SymbolAnalysisContext ctx, SyntaxToken identifier, string? tokenText, string? canonical)
    {
        if (string.IsNullOrEmpty(tokenText) || string.IsNullOrEmpty(canonical))
            return;

        ReadOnlySpan<char> tokenSpan = tokenText.AsSpan();
        ReadOnlySpan<char> canonicalSpan = canonical.AsSpan();

        if (tokenSpan.Equals(canonicalSpan, StringComparison.Ordinal))
            return;

        var location = identifier.GetLocation();
        if (location is null)
            return;

        var properties = ImmutableDictionary<string, string>.Empty
            .Add("CanonicalText", canonical);

        ctx.ReportDiagnostic(
            Diagnostic.Create(
                DiagnosticDescriptors.CasingMismatch,
                location,
                properties,
                canonical,
                tokenText));
    }

    private static void CompareAgainstDictionary(
        SymbolAnalysisContext ctx,
        SyntaxToken identifier,
        Lazy<ImmutableDictionary<string, string>>? lookupDictionary)
    {
        if (lookupDictionary is null)
            return;

        CompareAgainstDictionary(ctx, identifier, lookupDictionary.Value);
    }

    private static void CompareAgainstDictionary(
        SymbolAnalysisContext ctx,
        SyntaxToken identifier,
        ImmutableDictionary<string, string>? lookupDictionary)
    {
        if (lookupDictionary is null)
            return;

        string? tokenText = identifier.ValueText?.UnquoteIdentifier();
        if (string.IsNullOrEmpty(tokenText))
            return;

        if (!lookupDictionary.TryGetValue(tokenText, out string? canonical))
            return;

        ReportIfCasingMismatch(ctx, identifier, tokenText, canonical);
    }

    #endregion

    #region Static Data

    private static readonly Lazy<ImmutableDictionary<string, string>> _labelPropertyDictionary = new(() =>
        LabelPropertyHelper.GetAllLabelProperties()
                            .ToImmutableDictionary(s => s, s => s, StringComparer.OrdinalIgnoreCase));

    private static readonly Lazy<ImmutableDictionary<string, string>> _navTypeKindDictionary = new(() =>
    {
        var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var kind in Enum.GetNames(typeof(NavTypeKind)))
            builder[kind] = kind;
        builder["Database"] = "Database";
        return builder.ToImmutable();
    });

    private static readonly Lazy<ImmutableDictionary<string, string>> _symbolKindDictionary = new(() =>
    {
        var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var kind in Enum.GetNames(typeof(SymbolKind)))
        {
            var key = kind == "XmlPort" ? "Xmlport" : kind;
            builder[key] = key;
        }
        builder["Database"] = "Database";
        builder["ObjectType"] = "ObjectType";
        return builder.ToImmutable();
    });

    // Dynamically discovers canonical enum property values from the SDK's PropertyInfoLookup.
    // Iterates all SymbolKind × PropertyKind combinations and merges options per PropertyKind.
    // Self-maintaining: new enum properties added to the AL SDK are automatically picked up.
    private static readonly Lazy<Dictionary<PropertyKind, ImmutableDictionary<string, string>>> _enumPropertyValuesByKind = new(() =>
    {
        var result = new Dictionary<PropertyKind, ImmutableDictionary<string, string>>();

        var lookupMethod = typeof(PropertyInfoLookup).GetMethod("Lookup", BindingFlags.Public | BindingFlags.Static);
        if (lookupMethod is null)
            return result;

        Type[] sdkTypes;
        try { sdkTypes = typeof(PropertyInfoLookup).Assembly.GetTypes(); }
        catch (ReflectionTypeLoadException ex) { sdkTypes = ex.Types.Where(t => t != null).ToArray()!; }

        var enumPropTypeInfo = sdkTypes.FirstOrDefault(t => t?.Name == "EnumPropertyTypeInfo");
        if (enumPropTypeInfo is null)
            return result;

        var optionsProp = enumPropTypeInfo.GetProperty("Options", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (optionsProp is null)
            return result;

        PropertyInfo? nameProp = null;

#if NETSTANDARD2_1
        foreach (var sk in (SymbolKind[])Enum.GetValues(typeof(SymbolKind)))
#else
        foreach (var sk in Enum.GetValues<SymbolKind>())
#endif
        {
#if NETSTANDARD2_1
            foreach (var pk in (PropertyKind[])Enum.GetValues(typeof(PropertyKind)))
#else
            foreach (var pk in Enum.GetValues<PropertyKind>())
#endif
            {
                try
                {
                    var info = lookupMethod.Invoke(null, new object[] { sk, pk });
                    if (info?.GetType() != enumPropTypeInfo)
                        continue;

                    if (optionsProp.GetValue(info) is not IEnumerable options)
                        continue;

                    if (!result.TryGetValue(pk, out _))
                        result[pk] = ImmutableDictionary<string, string>.Empty;

                    var builder = result[pk].ToBuilder();
                    builder.KeyComparer = StringComparer.OrdinalIgnoreCase;

                    foreach (var opt in options)
                    {
                        nameProp ??= opt.GetType().GetProperty("Name");
                        if (nameProp?.GetValue(opt) is string name && !builder.ContainsKey(name))
                            builder[name] = name;
                    }

                    result[pk] = builder.ToImmutable();
                }
                catch
                {
                    // Silently skip combinations that fail (version compatibility)
                }
            }
        }

        return result;
    }, LazyThreadSafetyMode.PublicationOnly);

    // String-keyed version of _enumPropertyValuesByKind for direct property name lookups,
    // avoiding the need for GetDeclaredSymbol to obtain the PropertyKind enum value.
    private static readonly Lazy<Dictionary<string, ImmutableDictionary<string, string>>> _enumPropertyValuesByName = new(() =>
    {
        var result = new Dictionary<string, ImmutableDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var kvp in _enumPropertyValuesByKind.Value)
            result[kvp.Key.ToString()] = kvp.Value;
        return result;
    }, LazyThreadSafetyMode.PublicationOnly);

    // Declaration nodes whose child identifiers should be skipped (user-defined names).
    /// <summary>
    /// Equality comparer for (Text, Scope) tuples used in qualified name grouping.
    /// Uses a configurable string comparer for the text part and reference equality for scope.
    /// </summary>
    private sealed class ScopedTextComparer : IEqualityComparer<(string Text, SyntaxNode? Scope)>
    {
        private readonly StringComparer _textComparer;

        public ScopedTextComparer(StringComparer textComparer) => _textComparer = textComparer;

        public bool Equals((string Text, SyntaxNode? Scope) x, (string Text, SyntaxNode? Scope) y) =>
            ReferenceEquals(x.Scope, y.Scope) && _textComparer.Equals(x.Text, y.Text);

        public int GetHashCode((string Text, SyntaxNode? Scope) obj) =>
            HashCode.Combine(_textComparer.GetHashCode(obj.Text), RuntimeHelpers.GetHashCode(obj.Scope!));
    }

    private static readonly HashSet<SyntaxKind> _skipIdentifierParentKinds = new HashSet<SyntaxKind>
    {
        EnumProvider.SyntaxKind.CodeunitObject,
        EnumProvider.SyntaxKind.ControlAddInObject,
        EnumProvider.SyntaxKind.EnumType,
        EnumProvider.SyntaxKind.EnumValue,
        EnumProvider.SyntaxKind.EnumExtensionType,
        EnumProvider.SyntaxKind.Entitlement,
        EnumProvider.SyntaxKind.EventDeclaration,
        EnumProvider.SyntaxKind.Field,
        EnumProvider.SyntaxKind.Interface,
        EnumProvider.SyntaxKind.MethodDeclaration,
        EnumProvider.SyntaxKind.Parameter,
        EnumProvider.SyntaxKind.QueryColumn,
        EnumProvider.SyntaxKind.QueryDataItem,
        EnumProvider.SyntaxKind.QueryFilter,
        EnumProvider.SyntaxKind.QueryObject,
        EnumProvider.SyntaxKind.PageObject,
        EnumProvider.SyntaxKind.PageExtensionObject,
        EnumProvider.SyntaxKind.PageCustomizationObject,
        EnumProvider.SyntaxKind.PermissionSet,
        EnumProvider.SyntaxKind.PermissionSetExtension,
        EnumProvider.SyntaxKind.ProfileObject,
        EnumProvider.SyntaxKind.ProfileExtensionObject,
        EnumProvider.SyntaxKind.ReportColumn,
        EnumProvider.SyntaxKind.ReportObject,
        EnumProvider.SyntaxKind.ReportExtensionObject,
        EnumProvider.SyntaxKind.ReportDataItem,
        EnumProvider.SyntaxKind.ReportLabel,
        EnumProvider.SyntaxKind.ReportLayout,
        EnumProvider.SyntaxKind.ReturnValue,
        EnumProvider.SyntaxKind.TableObject,
        EnumProvider.SyntaxKind.TableExtensionObject,
        EnumProvider.SyntaxKind.XmlPortObject
    };

    #endregion
}
