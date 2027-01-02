using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Packaging;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.LinterCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class InternalProcedureNotReferenced : DiagnosticAnalyzer
{
    private sealed class MethodSymbolAnalyzer : IDisposable
    {
        private readonly HashSet<string> methodNames = new(SemanticFacts.NameEqualityComparer);
        private readonly PooledDictionary<IMethodSymbol, string> methodSymbols = PooledDictionary<IMethodSymbol, string>.GetInstance();
        private readonly PooledDictionary<IMethodSymbol, string> internalMethodsUnused = PooledDictionary<IMethodSymbol, string>.GetInstance();
        private readonly PooledDictionary<IMethodSymbol, string> internalMethodsUsedInCurrentObject = PooledDictionary<IMethodSymbol, string>.GetInstance();
        private readonly PooledDictionary<IMethodSymbol, string> internalMethodsThatCannotBeLocal = PooledDictionary<IMethodSymbol, string>.GetInstance();

        // Not in the constructor: a cancellation there would leave the pooled dictionaries without an owner that returns them.
        public void CollectCandidates(CompilationAnalysisContext compilationAnalysisContext)
        {
            NavAppManifest? manifest = ManifestHelper.GetManifest(compilationAnalysisContext.Compilation);
            if (manifest is not null && manifest.InternalsVisibleTo is not null && manifest.InternalsVisibleTo.Any())
            {
                return;
            }

            ImmutableArray<IApplicationObjectTypeSymbol>.Enumerator objectEnumerator = compilationAnalysisContext.Compilation.GetDeclaredApplicationObjectSymbols().GetEnumerator();
            while (objectEnumerator.MoveNext())
            {
                compilationAnalysisContext.CancellationToken.ThrowIfCancellationRequested();

                IApplicationObjectTypeSymbol applicationSymbol = objectEnumerator.Current;
                ImmutableArray<ISymbol>.Enumerator objectMemberEnumerator = applicationSymbol.GetMembers().GetEnumerator();
                while (objectMemberEnumerator.MoveNext())
                {
                    ISymbol objectMember = objectMemberEnumerator.Current;
                    if (objectMember.Kind == EnumProvider.SymbolKind.Method)
                    {
                        if (objectMember is IMethodSymbol methodSymbol && MethodNeedsReferenceCheck(methodSymbol))
                        {
                            methodNames.Add(methodSymbol.Name);
                            methodSymbols.Add(methodSymbol, methodSymbol.Name);
                            internalMethodsUnused.Add(methodSymbol, methodSymbol.Name);
                        }
                    }
                }
            }
        }

        private static bool MethodNeedsReferenceCheck(IMethodSymbol methodSymbol)
        {
            if (methodSymbol.MethodKind != EnumProvider.MethodKind.Method)
            {
                return false;
            }
            if (methodSymbol.IsObsoletePending)
            {
                return false;
            }
            if (methodSymbol.IsHandler())
            {
                return false;
            }
            if (methodSymbol.Attributes.Any(attr => attr.AttributeKind == EnumProvider.AttributeKind.Test))
            {
                return false;
            }
            // A procedure of an obsolete object is going away with it, and the caller of an interface implementation is the interface
            IApplicationObjectTypeSymbol? objectSymbol = methodSymbol.GetContainingApplicationObjectTypeSymbol();
            if (objectSymbol is not null && (objectSymbol.IsObsolete() || objectSymbol.MethodImplementsInterfaceMethod(methodSymbol)))
            {
                return false;
            }
            if (!methodSymbol.IsInternal)
            {
                // Check if public procedure in internal object
                if (methodSymbol.DeclaredAccessibility == EnumProvider.Accessibility.Public && objectSymbol is not null)
                {
                    // If the containing object is not an internal object, then we do not need to check for references for this public procedure.
                    if (objectSymbol.DeclaredAccessibility != EnumProvider.Accessibility.Internal)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            // If the procedure has signature ProcedureName(HostNotification: Notification) or ProcedureName(ErrorInfo: ErrorInfo), then the procedure does not need a reference check
            if (methodSymbol.Parameters.Length == 1)
            {
                ITypeSymbol firstParameterTypeSymbol = methodSymbol.Parameters[0].ParameterType;
                if (firstParameterTypeSymbol.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Notification || firstParameterTypeSymbol.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.ErrorInfo)
                {
                    return false;
                }
            }

            return true;
        }

        public void AnalyzeObjectSyntax(CompilationAnalysisContext compilationAnalysisContext)
        {
            if (methodSymbols.Count == 0)
            {
                return;
            }

            Compilation compilation = compilationAnalysisContext.Compilation;
            ImmutableArray<SyntaxTree>.Enumerator enumerator = compilation.SyntaxTrees.GetEnumerator();
            while (enumerator.MoveNext())
            {
                compilationAnalysisContext.CancellationToken.ThrowIfCancellationRequested();

                if (methodSymbols.Count == 0)
                {
                    break;
                }

                SyntaxTree syntaxTree = enumerator.Current;
                SemanticModel semanticModel = compilation.GetSemanticModel(syntaxTree);

                syntaxTree.GetRoot().WalkDescendantsAndPerformAction(delegate (SyntaxNode syntaxNode)
                {
                    if (methodSymbols.Count == 0)
                    {
                        return;
                    }
                    if (syntaxNode.Parent.IsKind(EnumProvider.SyntaxKind.MethodDeclaration) || !syntaxNode.IsKind(EnumProvider.SyntaxKind.IdentifierName))
                    {
                        return;
                    }
                    if (syntaxNode is not IdentifierNameSyntax identifierNameSyntax || identifierNameSyntax.Identifier.ValueText is null)
                    {
                        return;
                    }
                    // ValueText keeps the quotes of a quoted identifier ("My Procedure") while ISymbol.Name does not,
                    // so the name pre-filter unquotes before it compares with the collected symbol names.
                    if (methodNames.Contains(identifierNameSyntax.Identifier.ValueText.UnquoteIdentifier()) && TryGetSymbolFromIdentifier(semanticModel, identifierNameSyntax, EnumProvider.SymbolKind.Method, out var methodSymbol))
                    {
                        // The name can also resolve to an excluded procedure, which was not collected.
                        if (methodSymbol is not null && methodSymbols.ContainsKey(methodSymbol))
                        {
                            // A call inside the procedure's own declaration is recursion and does not make the procedure used,
                            // but on another instance it still needs the procedure to stay internal.
                            bool isRecursion = IsInsideDeclaration(syntaxNode, methodSymbol);
                            if (methodSymbol.IsInternal)
                            {
                                if (!IsDeclaredIn(methodSymbol, syntaxNode.GetContainingApplicationObjectSyntax())
                                    || IsCalledOnAnotherInstance(semanticModel, identifierNameSyntax))
                                {
                                    internalMethodsThatCannotBeLocal[methodSymbol] = methodSymbol.Name;
                                }
                                else if (!isRecursion)
                                {
                                    internalMethodsUsedInCurrentObject[methodSymbol] = methodSymbol.Name;
                                }
                            }
                            if (!isRecursion)
                            {
                                internalMethodsUnused.Remove(methodSymbol);
                            }
                        }
                    }
                });
            }
        }

        // Compared by location: SemanticModel.GetDeclaredSymbol scans the whole namespace for an object with a quoted name.
        private static bool IsDeclaredIn(IMethodSymbol methodSymbol, ApplicationObjectSyntax? objectSyntax)
        {
            return objectSyntax is not null
                && methodSymbol.DeclaringSyntaxReference is { } declaration
                && declaration.SyntaxTree == objectSyntax.SyntaxTree
                && objectSyntax.Span.Contains(declaration.Span);
        }

        private static bool IsInsideDeclaration(SyntaxNode reference, IMethodSymbol methodSymbol)
        {
            return methodSymbol.DeclaringSyntaxReference is { } declaration
                && declaration.SyntaxTree == reference.SyntaxTree
                && declaration.Span.Contains(reference.Span);
        }

        // A local procedure is callable only bare or through `this`. A `Rec` call is the same instance and can be written bare;
        // a call on any other receiver cannot. Read from the operation, because inside `with Parent do` a bare call has a receiver too.
        // For assignment syntax (`Parent.Proc := Value`) the operation at the name is an invalid rebind whose Instance is still the receiver.
        private static bool IsCalledOnAnotherInstance(SemanticModel semanticModel, IdentifierNameSyntax procedureName)
        {
            SyntaxNode call = procedureName.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == procedureName
                ? memberAccess
                : procedureName;
            IOperation? receiver = (semanticModel.GetOperation(call) as IInvocationExpression)?.Instance?.UnwrapConversions();
            if (receiver is null)
            {
                return false;
            }

            // The kind resolves to default on SDKs that predate `this`
            OperationKind thisReferenceKind = EnumProvider.OperationKind.ThisReference;
            if (thisReferenceKind != default && receiver.Kind == thisReferenceKind)
            {
                return false;
            }

            // xRec is synthesized too, and a declared variable can be named Rec
            return receiver.GetSymbolSafe() is not { IsSynthesized: true } symbol || !SemanticFacts.IsSameName(symbol.Name, "Rec");
        }

        internal static bool TryGetSymbolFromIdentifier(SemanticModel semanticModel, IdentifierNameSyntax identifierName, SymbolKind symbolKind, out IMethodSymbol? methodSymbol)
        {
            methodSymbol = null;
            SymbolInfo symbolInfo = semanticModel.GetSymbolInfo(identifierName);
            ISymbol? symbol = symbolInfo.Symbol;
            if (symbol is null)
            {
                // A single-parameter procedure can be called with assignment syntax (`Obj.Proc := Value`).
                // The binder turns the whole statement into the invocation, so the identifier itself
                // stays unresolved and the invoked method is only reachable from the statement's operation.
                methodSymbol = semanticModel.GetMethodInvokedByAssignmentSyntax(identifierName);
                return methodSymbol is not null;
            }
            if (symbol.Kind != symbolKind)
            {
                return false;
            }
            methodSymbol = symbolInfo.Symbol as IMethodSymbol;
            if (methodSymbol is null)
            {
                return false;
            }
            return true;
        }

        public void ReportUnchangedReferencePassedParameters(Action<Diagnostic> action)
        {
            if (internalMethodsUnused.Count == 0)
            {
                return;
            }
            foreach (KeyValuePair<IMethodSymbol, string> unusedInternalMethod in internalMethodsUnused)
            {
                IMethodSymbol methodSymbol = unusedInternalMethod.Key;
                IApplicationObjectTypeSymbol? objectSymbol = methodSymbol.GetContainingApplicationObjectTypeSymbol();
                if (objectSymbol is null) continue;

                Diagnostic diagnostic = Diagnostic.Create(DiagnosticDescriptors.InternalProcedureNotReferenced, methodSymbol.OriginalDefinition.GetLocation(), methodSymbol.DeclaredAccessibility.ToString().ToLowerInvariant(), methodSymbol.Name.QuoteIdentifierIfNeededWithReflection(), objectSymbol.NavTypeKind, objectSymbol.Name.QuoteIdentifierIfNeededWithReflection(), objectSymbol.DeclaredAccessibility);
                action(diagnostic);
            }
        }

        public void ReportInternalMethodOnlyReferencedInCurrentObject(Action<Diagnostic> action)
        {
            var internalMethodsUsedOnlyInCurrentObject = internalMethodsUsedInCurrentObject.Except(internalMethodsThatCannotBeLocal);

            foreach (KeyValuePair<IMethodSymbol, string> internalMethodPair in internalMethodsUsedOnlyInCurrentObject)
            {
                IMethodSymbol methodSymbol = internalMethodPair.Key;
                IApplicationObjectTypeSymbol? objectSymbol = methodSymbol.GetContainingApplicationObjectTypeSymbol();
                if (objectSymbol is null) continue;

                Diagnostic diagnostic = Diagnostic.Create(DiagnosticDescriptors.InternalProcedureOnlyUsedInCurrentObject, methodSymbol.OriginalDefinition.GetLocation(), methodSymbol.DeclaredAccessibility.ToString().ToLowerInvariant(), methodSymbol.Name.QuoteIdentifierIfNeededWithReflection(), objectSymbol.NavTypeKind, objectSymbol.Name.QuoteIdentifierIfNeededWithReflection(), objectSymbol.DeclaredAccessibility);
                action(diagnostic);
            }
        }

        public void Dispose()
        {
            methodSymbols.Free();
            internalMethodsUnused.Free();
            internalMethodsUsedInCurrentObject.Free();
            internalMethodsThatCannotBeLocal.Free();
        }
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.InternalProcedureNotReferenced,
            DiagnosticDescriptors.InternalProcedureOnlyUsedInCurrentObject);

    public override void Initialize(AnalysisContext context)
    {
        context.RegisterCompilationAction(CheckApplicationObjects);
    }

    private static void CheckApplicationObjects(CompilationAnalysisContext compilationAnalysisContext)
    {
        using MethodSymbolAnalyzer methodSymbolAnalyzer = new MethodSymbolAnalyzer();
        methodSymbolAnalyzer.CollectCandidates(compilationAnalysisContext);
        methodSymbolAnalyzer.AnalyzeObjectSyntax(compilationAnalysisContext);
        methodSymbolAnalyzer.ReportUnchangedReferencePassedParameters(compilationAnalysisContext.ReportDiagnostic);
        methodSymbolAnalyzer.ReportInternalMethodOnlyReferencedInCurrentObject(compilationAnalysisContext.ReportDiagnostic);
    }
}