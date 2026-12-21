using System.Collections.Immutable;
using NavCodeAnalysis = Microsoft.Dynamics.Nav.CodeAnalysis;
using NavCodeAnalysisSemantics = Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;

namespace ALCops.Common.Reflection;

/// <summary>
/// Centralized enum provider for enum parsing with reflection and caching.
/// IMPORTANT: Do not use Enum.Parse directly in the codebase.
/// All enum access should go through this provider for performance and consistency.
/// 
/// WHY WE USE REFLECTION INSTEAD OF DIRECT ENUM REFERENCES:
/// - The Microsoft.Dynamics.Nav.CodeAnalysis dependencies frequently introduce breaking changes with enum values
/// - Direct enum references would break compilation when dependencies are updated
/// - Using reflection (Enum.Parse) maintains backward compatibility across dependency versions
/// - This approach allows the analyzer to work with multiple versions of the Nav CodeAnalysis libraries
/// 
/// To add new enum values:
/// 1. Add the property to the appropriate nested class
/// 2. Follow the naming convention: <c>PropertyName => ParseEnum&lt;NavCodeAnalysis.EnumType&gt;(nameof(NavCodeAnalysis.EnumType.EnumValue))</c>
///
/// PERFORMANCE BENEFITS:
/// - First access: Parses enum using reflection (~1000ns) - one-time cost per enum value
/// - Subsequent access: Returns cached value (~50ns) - 20x faster
/// - Thread-safe lazy initialization with no contention using <see cref="Lazy{T}"/>
/// - Zero extra memory allocations after initialization
/// </summary>
public static class EnumProvider
{
    /// <summary>
    /// Internal method for parsing enums with caching.
    /// DO NOT call this directly - use the nested classes instead.
    ///
    /// This method uses reflection to parse enum values from strings, providing
    /// backward compatibility when enum definitions change between dependency versions.
    /// A value that does not exist in the loaded SDK resolves to <paramref name="fallback"/>. The default
    /// fallback is only safe when <c>default(T)</c> is an inert member (e.g. <c>None</c>); nested classes
    /// whose enum has a meaningful zero value must pass an explicit fallback (see <see cref="SymbolKind"/>).
    /// </summary>
    private static T ParseEnum<T>(string value, T fallback = default) where T : struct, Enum
    {
        // Each call creates a new Lazy<T>, but the actual parsing only happens once per unique value
        var lazy = new Lazy<T>(() =>
        {
            try
            {
                return Enum.Parse<T>(value);
            }
            catch (ArgumentException)
            {
                // Enum value doesn't exist in this version
                return fallback;
            }
        }, LazyThreadSafetyMode.PublicationOnly);

        return lazy.Value;
    }

    /// <summary>
    /// ActionKind enum values
    /// </summary>
    public static class ActionKind
    {
        // default(ActionKind) is Area, so no member of this class may fall back to it: an unresolved kind
        // would then read as an action area and match every comparison against Area. Every member goes
        // through Parse, whose out-of-range sentinel matches no real kind and keeps every comparison false.
        private const NavCodeAnalysis.ActionKind Unresolved = (NavCodeAnalysis.ActionKind)int.MaxValue;

        private static NavCodeAnalysis.ActionKind Parse(string name) =>
            ParseEnum(name, Unresolved);

        private static readonly Lazy<NavCodeAnalysis.ActionKind> _action =
            new(() => Parse(nameof(NavCodeAnalysis.ActionKind.Action)));
        private static readonly Lazy<NavCodeAnalysis.ActionKind> _actionRef =
            new(() => Parse(nameof(NavCodeAnalysis.ActionKind.ActionRef)));
        private static readonly Lazy<NavCodeAnalysis.ActionKind> _area =
            new(() => Parse(nameof(NavCodeAnalysis.ActionKind.Area)));
        private static readonly Lazy<NavCodeAnalysis.ActionKind> _group =
            new(() => Parse(nameof(NavCodeAnalysis.ActionKind.Group)));
        // String form: the member is absent from the oldest supported SDK, which also cannot compile a
        // systemaction, so it resolves to the sentinel there.
        private static readonly Lazy<NavCodeAnalysis.ActionKind> _systemAction =
            new(() => Parse("SystemAction"));

        public static NavCodeAnalysis.ActionKind Action => _action.Value;
        public static NavCodeAnalysis.ActionKind ActionRef => _actionRef.Value;
        public static NavCodeAnalysis.ActionKind Area => _area.Value;
        public static NavCodeAnalysis.ActionKind Group => _group.Value;
        public static NavCodeAnalysis.ActionKind SystemAction => _systemAction.Value;
    }

    /// <summary>
    /// ActionAreaKind enum values
    /// </summary>
    public static class ActionAreaKind
    {
        public static readonly Lazy<ImmutableDictionary<string, string>> CanonicalNames =
            CreateEnumDictionary<NavCodeAnalysis.Symbols.ActionAreaKind>();
    }

    /// <summary>
    /// Accessibility enum values
    /// </summary>
    public static class Accessibility
    {
        private static readonly Lazy<NavCodeAnalysis.Symbols.Accessibility> _internal =
            new(() => ParseEnum<NavCodeAnalysis.Symbols.Accessibility>(nameof(NavCodeAnalysis.Symbols.Accessibility.Internal)));
        private static readonly Lazy<NavCodeAnalysis.Symbols.Accessibility> _local =
            new(() => ParseEnum<NavCodeAnalysis.Symbols.Accessibility>(nameof(NavCodeAnalysis.Symbols.Accessibility.Local)));
        private static readonly Lazy<NavCodeAnalysis.Symbols.Accessibility> _protected =
            new(() => ParseEnum<NavCodeAnalysis.Symbols.Accessibility>(nameof(NavCodeAnalysis.Symbols.Accessibility.Protected)));
        private static readonly Lazy<NavCodeAnalysis.Symbols.Accessibility> _public =
            new(() => ParseEnum<NavCodeAnalysis.Symbols.Accessibility>(nameof(NavCodeAnalysis.Symbols.Accessibility.Public)));

        public static NavCodeAnalysis.Symbols.Accessibility Internal => _internal.Value;
        public static NavCodeAnalysis.Symbols.Accessibility Local => _local.Value;
        public static NavCodeAnalysis.Symbols.Accessibility Protected => _protected.Value;
        public static NavCodeAnalysis.Symbols.Accessibility Public => _public.Value;
    }
    /// <summary>
    /// AreaKind enum values
    /// </summary>
    public static class AreaKind
    {
        public static readonly Lazy<ImmutableDictionary<string, string>> CanonicalNames =
            CreateEnumDictionary<NavCodeAnalysis.Symbols.AreaKind>();
    }

    /// <summary>
    /// AttributeKind enum values
    /// </summary>
    public static class AttributeKind
    {
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _businessEvent =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.BusinessEvent)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _confirmHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.ConfirmHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _eventSubscriber =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.EventSubscriber)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _filterPageHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.FilterPageHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _httpClientHandler =
#if NETSTANDARD2_1
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>("HttpClientHandler"));
#else
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.HttpClientHandler)));
#endif
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _hyperlinkHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.HyperlinkHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _inherentPermissions =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.InherentPermissions)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _integrationEvent =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.IntegrationEvent)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _internalEvent =
                  new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.InternalEvent)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _messageHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.MessageHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _modalPageHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.ModalPageHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _pageHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.PageHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _recallNotificationHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.RecallNotificationHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _reportHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.ReportHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _requestPageHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.RequestPageHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _sendNotificationHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.SendNotificationHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _sessionSettingsHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.SessionSettingsHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _strMenuHandler =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.StrMenuHandler)));
        private static readonly Lazy<NavCodeAnalysis.InternalSyntax.AttributeKind> _test =
            new(() => ParseEnum<NavCodeAnalysis.InternalSyntax.AttributeKind>(nameof(NavCodeAnalysis.InternalSyntax.AttributeKind.Test)));

        public static readonly Lazy<ImmutableDictionary<string, string>> CanonicalNames =
            CreateEnumDictionary<NavCodeAnalysis.InternalSyntax.AttributeKind>();

        public static NavCodeAnalysis.InternalSyntax.AttributeKind BusinessEvent => _businessEvent.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind ConfirmHandler => _confirmHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind EventSubscriber => _eventSubscriber.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind FilterPageHandler => _filterPageHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind HttpClientHandler => _httpClientHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind HyperlinkHandler => _hyperlinkHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind InherentPermissions => _inherentPermissions.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind IntegrationEvent => _integrationEvent.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind InternalEvent => _internalEvent.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind MessageHandler => _messageHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind ModalPageHandler => _modalPageHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind PageHandler => _pageHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind RecallNotificationHandler => _recallNotificationHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind ReportHandler => _reportHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind RequestPageHandler => _requestPageHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind SendNotificationHandler => _sendNotificationHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind SessionSettingsHandler => _sessionSettingsHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind StrMenuHandler => _strMenuHandler.Value;
        public static NavCodeAnalysis.InternalSyntax.AttributeKind Test => _test.Value;
    }

    /// <summary>
    /// BinaryOperationKind enum values
    /// </summary>
    public static class BinaryOperationKind
    {
        private static readonly Lazy<NavCodeAnalysis.BinaryOperationKind> _booleanConditionalOr =
            new(() => ParseEnum<NavCodeAnalysis.BinaryOperationKind>(nameof(NavCodeAnalysis.BinaryOperationKind.BooleanConditionalOr)));
        private static readonly Lazy<NavCodeAnalysis.BinaryOperationKind> _booleanOr =
            new(() => ParseEnum<NavCodeAnalysis.BinaryOperationKind>(nameof(NavCodeAnalysis.BinaryOperationKind.BooleanOr)));

        public static NavCodeAnalysis.BinaryOperationKind BooleanConditionalOr => _booleanConditionalOr.Value;
        public static NavCodeAnalysis.BinaryOperationKind BooleanOr => _booleanOr.Value;
    }

    /// <summary>
    /// ChangeKind enum values
    /// </summary>
    public static class ChangeKind
    {
        // default(ChangeKind) is Add, a real change kind, so a member missing from the loaded SDK must not
        // resolve to it: a ChangeKind == Modify guard would then match every add block. The out-of-range
        // sentinel matches no real kind and keeps every comparison false.
        private const NavCodeAnalysis.Symbols.ChangeKind Unresolved = (NavCodeAnalysis.Symbols.ChangeKind)int.MaxValue;

        private static readonly Lazy<NavCodeAnalysis.Symbols.ChangeKind> _modify =
            new(() => ParseEnum(nameof(NavCodeAnalysis.Symbols.ChangeKind.Modify), Unresolved));

        public static NavCodeAnalysis.Symbols.ChangeKind Modify => _modify.Value;
    }

    /// <summary>
    /// CodeunitSubtypeKind enum values
    /// </summary>
    public static class CodeunitSubtypeKind
    {
        // default(CodeunitSubtypeKind) is Normal (0), the subtype of every ordinary codeunit, so a member missing
        // from the loaded SDK must not resolve to it: a Subtype == Test guard would then match every codeunit.
        // An out-of-range value never equals a real subtype.
        private const NavCodeAnalysis.CodeunitSubtypeKind Unresolved = (NavCodeAnalysis.CodeunitSubtypeKind)int.MaxValue;

        private static NavCodeAnalysis.CodeunitSubtypeKind Parse(string name) =>
            ParseEnum(name, Unresolved);

        private static readonly Lazy<NavCodeAnalysis.CodeunitSubtypeKind> _install =
            new(() => Parse(nameof(NavCodeAnalysis.CodeunitSubtypeKind.Install)));
        private static readonly Lazy<NavCodeAnalysis.CodeunitSubtypeKind> _test =
            new(() => Parse(nameof(NavCodeAnalysis.CodeunitSubtypeKind.Test)));
        private static readonly Lazy<NavCodeAnalysis.CodeunitSubtypeKind> _testRunner =
            new(() => Parse(nameof(NavCodeAnalysis.CodeunitSubtypeKind.TestRunner)));
        private static readonly Lazy<NavCodeAnalysis.CodeunitSubtypeKind> _upgrade =
            new(() => Parse(nameof(NavCodeAnalysis.CodeunitSubtypeKind.Upgrade)));

        public static NavCodeAnalysis.CodeunitSubtypeKind Install => _install.Value;
        public static NavCodeAnalysis.CodeunitSubtypeKind Test => _test.Value;
        public static NavCodeAnalysis.CodeunitSubtypeKind TestRunner => _testRunner.Value;
        public static NavCodeAnalysis.CodeunitSubtypeKind Upgrade => _upgrade.Value;
    }
    /// <summary>
    /// ControlKind enum values
    /// </summary>
    public static class ControlKind
    {
        // default(ControlKind) is Area, so no member of this class may fall back to it: an unresolved kind
        // would then read as a layout area and match every comparison against Area. Every member goes
        // through Parse, whose out-of-range sentinel matches no real kind and keeps every comparison false.
        private const NavCodeAnalysis.ControlKind Unresolved = (NavCodeAnalysis.ControlKind)int.MaxValue;

        private static NavCodeAnalysis.ControlKind Parse(string name) =>
            ParseEnum(name, Unresolved);

        private static readonly Lazy<NavCodeAnalysis.ControlKind> _area =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.Area)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _field =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.Field)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _grid =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.Grid)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _part =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.Part)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _repeater =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.Repeater)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _systemPart =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.SystemPart)));
        private static readonly Lazy<NavCodeAnalysis.ControlKind> _userControl =
            new(() => Parse(nameof(NavCodeAnalysis.ControlKind.UserControl)));

        public static NavCodeAnalysis.ControlKind Area => _area.Value;
        public static NavCodeAnalysis.ControlKind Field => _field.Value;
        public static NavCodeAnalysis.ControlKind Grid => _grid.Value;
        public static NavCodeAnalysis.ControlKind Part => _part.Value;
        public static NavCodeAnalysis.ControlKind Repeater => _repeater.Value;
        public static NavCodeAnalysis.ControlKind SystemPart => _systemPart.Value;
        public static NavCodeAnalysis.ControlKind UserControl => _userControl.Value;
    }
    /// <summary>
    /// DirectionKind enum values
    /// </summary>
    public static class DirectionKind
    {
        private static readonly Lazy<NavCodeAnalysis.DirectionKind> _import =
            new(() => ParseEnum<NavCodeAnalysis.DirectionKind>(nameof(NavCodeAnalysis.DirectionKind.Import)));
        private static readonly Lazy<NavCodeAnalysis.DirectionKind> _export =
            new(() => ParseEnum<NavCodeAnalysis.DirectionKind>(nameof(NavCodeAnalysis.DirectionKind.Export)));
        private static readonly Lazy<NavCodeAnalysis.DirectionKind> _both =
            new(() => ParseEnum<NavCodeAnalysis.DirectionKind>(nameof(NavCodeAnalysis.DirectionKind.Both)));

        public static NavCodeAnalysis.DirectionKind Import => _import.Value;
        public static NavCodeAnalysis.DirectionKind Export => _export.Value;
        public static NavCodeAnalysis.DirectionKind Both => _both.Value;
    }
    /// <summary>
    /// Feature enum values
    /// </summary>
    public static class Feature
    {
        private static readonly Lazy<NavCodeAnalysis.Feature> _addPageControlInPageCustomization =
            new(() => ParseEnum<NavCodeAnalysis.Feature>(nameof(NavCodeAnalysis.Feature.AddPageControlInPageCustomization)));
        private static readonly Lazy<NavCodeAnalysis.Feature> _identifiersInEventSubscribers =
            new(() => ParseEnum<NavCodeAnalysis.Feature>(nameof(NavCodeAnalysis.Feature.IdentifiersInEventSubscribers)));

        public static NavCodeAnalysis.Feature AddPageControlInPageCustomization => _addPageControlInPageCustomization.Value;
        public static NavCodeAnalysis.Feature IdentifiersInEventSubscribers => _identifiersInEventSubscribers.Value;
    }

    public static class CompilerFeatures
    {
        private static readonly Lazy<ImmutableDictionary<string, NavCodeAnalysis.CompilerFeatures>> _manifestFeatures =
            new(CreateManifestFeatures, LazyThreadSafetyMode.PublicationOnly);

        private static readonly ImmutableDictionary<string, string> _manifestToCompilerNames =
            ImmutableDictionary.CreateRange(StringComparer.Ordinal, new[]
            {
                new KeyValuePair<string, string>("TranslationFile", "GenerateXliffTranslationFile"),
                new KeyValuePair<string, string>("GenerateCaptions", "GenerateTranslationCaptionRelated"),
                new KeyValuePair<string, string>("Personalization", "GeneratePersonalization"),
                new KeyValuePair<string, string>("Configuration", "GenerateConfiguration"),
                new KeyValuePair<string, string>("AllTranslationItems", "GenerateTranslationForEverything")
            });

        public static bool TryGetValue(string manifestFeatureName, out NavCodeAnalysis.CompilerFeatures value) =>
            _manifestFeatures.Value.TryGetValue(manifestFeatureName, out value);

        private static ImmutableDictionary<string, NavCodeAnalysis.CompilerFeatures> CreateManifestFeatures()
        {
            var builder = ImmutableDictionary.CreateBuilder<string, NavCodeAnalysis.CompilerFeatures>(StringComparer.Ordinal);

            foreach (string compilerFeatureName in Enum.GetNames(typeof(NavCodeAnalysis.CompilerFeatures)))
            {
                if (Enum.TryParse(compilerFeatureName, out NavCodeAnalysis.CompilerFeatures feature))
                    builder[compilerFeatureName] = feature;
            }

            foreach (KeyValuePair<string, string> alias in _manifestToCompilerNames)
            {
                if (builder.TryGetValue(alias.Value, out NavCodeAnalysis.CompilerFeatures feature))
                    builder[alias.Key] = feature;
            }

            return builder.ToImmutable();
        }
    }

    /// <summary>
    /// FieldClassKind enum values
    /// </summary>
    public static class FieldClassKind
    {
        private static readonly Lazy<NavCodeAnalysis.FieldClassKind> _flowField =
            new(() => ParseEnum<NavCodeAnalysis.FieldClassKind>(nameof(NavCodeAnalysis.FieldClassKind.FlowField)));
        private static readonly Lazy<NavCodeAnalysis.FieldClassKind> _flowFilter =
            new(() => ParseEnum<NavCodeAnalysis.FieldClassKind>(nameof(NavCodeAnalysis.FieldClassKind.FlowFilter)));
        private static readonly Lazy<NavCodeAnalysis.FieldClassKind> _normal =
            new(() => ParseEnum<NavCodeAnalysis.FieldClassKind>(nameof(NavCodeAnalysis.FieldClassKind.Normal)));

        public static NavCodeAnalysis.FieldClassKind FlowField => _flowField.Value;
        public static NavCodeAnalysis.FieldClassKind FlowFilter => _flowFilter.Value;
        public static NavCodeAnalysis.FieldClassKind Normal => _normal.Value;
    }
    /// <summary>
    /// LoopKind enum values (from Microsoft.Dynamics.Nav.CodeAnalysis.Semantics)
    /// </summary>
    public static class LoopKind
    {
        private static readonly Lazy<NavCodeAnalysisSemantics.LoopKind> _while =
            new(() => ParseEnum<NavCodeAnalysisSemantics.LoopKind>(nameof(NavCodeAnalysisSemantics.LoopKind.While)));
        private static readonly Lazy<NavCodeAnalysisSemantics.LoopKind> _repeat =
            new(() => ParseEnum<NavCodeAnalysisSemantics.LoopKind>(nameof(NavCodeAnalysisSemantics.LoopKind.Repeat)));

        public static NavCodeAnalysisSemantics.LoopKind While => _while.Value;
        public static NavCodeAnalysisSemantics.LoopKind Repeat => _repeat.Value;
    }
    /// <summary>
    /// MethodKind enum values
    /// </summary>
    public static class MethodKind
    {
        private static readonly Lazy<NavCodeAnalysis.MethodKind> _builtInMethod =
            new(() => ParseEnum<NavCodeAnalysis.MethodKind>(nameof(NavCodeAnalysis.MethodKind.BuiltInMethod)));
        private static readonly Lazy<NavCodeAnalysis.MethodKind> _declareMethod =
            new(() => ParseEnum<NavCodeAnalysis.MethodKind>(nameof(NavCodeAnalysis.MethodKind.DeclareMethod)));
        private static readonly Lazy<NavCodeAnalysis.MethodKind> _method =
            new(() => ParseEnum<NavCodeAnalysis.MethodKind>(nameof(NavCodeAnalysis.MethodKind.Method)));
        private static readonly Lazy<NavCodeAnalysis.MethodKind> _trigger =
             new(() => ParseEnum<NavCodeAnalysis.MethodKind>(nameof(NavCodeAnalysis.MethodKind.Trigger)));
        private static readonly Lazy<NavCodeAnalysis.MethodKind> _property =
            new(() => ParseEnum<NavCodeAnalysis.MethodKind>(nameof(NavCodeAnalysis.MethodKind.Property)));


        public static NavCodeAnalysis.MethodKind BuiltInMethod => _builtInMethod.Value;
        public static NavCodeAnalysis.MethodKind DeclareMethod => _declareMethod.Value;
        public static NavCodeAnalysis.MethodKind Method => _method.Value;
        public static NavCodeAnalysis.MethodKind Trigger => _trigger.Value;
        public static NavCodeAnalysis.MethodKind Property => _property.Value;
    }
    /// <summary>
    /// NavTypeKind enum values
    /// </summary>
    public static class NavTypeKind
    {
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _action =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Action)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _bigInteger =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.BigInteger)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _blob =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Blob)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _boolean =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Boolean)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _char =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Char)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _code =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Code)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _codeunit =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Codeunit)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _controlAddIn =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.ControlAddIn)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _currPage =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.CurrPage)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _decimal =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Decimal)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _dialog =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Dialog)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _dotNet =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.DotNet)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _dataTransfer =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.DataTransfer)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _duration =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Duration)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _enum =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Enum)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _errorInfo =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.ErrorInfo)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _fieldRef =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.FieldRef)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _filterPageBuilder =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.FilterPageBuilder)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _guid =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Guid)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _httpClient =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.HttpClient)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _httpHeaders =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.HttpHeaders)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _integer =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Integer)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _interface =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Interface)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _joker =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Joker)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _label =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Label)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _list =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.List)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _media =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Media)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _mediaSet =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.MediaSet)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _none =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.None)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _notification =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Notification)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _methodReference =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.MethodReference)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _option =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Option)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _page =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Page)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _pageExtension =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.PageExtension)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _query =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Query)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _record =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Record)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _recordId =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.RecordId)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _recordRef =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.RecordRef)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _report =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Report)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _secretText =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.SecretText)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _string =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.String)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _tableExtension =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.TableExtension)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _tableFilter =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.TableFilter)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _testPage =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.TestPage)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _text =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Text)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _variant =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.Variant)));
        private static readonly Lazy<NavCodeAnalysis.NavTypeKind> _xmlPort =
            new(() => ParseEnum<NavCodeAnalysis.NavTypeKind>(nameof(NavCodeAnalysis.NavTypeKind.XmlPort)));

        public static NavCodeAnalysis.NavTypeKind Action => _action.Value;
        public static NavCodeAnalysis.NavTypeKind BigInteger => _bigInteger.Value;
        public static NavCodeAnalysis.NavTypeKind Blob => _blob.Value;
        public static NavCodeAnalysis.NavTypeKind Boolean => _boolean.Value;
        public static NavCodeAnalysis.NavTypeKind Char => _char.Value;
        public static NavCodeAnalysis.NavTypeKind Code => _code.Value;
        public static NavCodeAnalysis.NavTypeKind Codeunit => _codeunit.Value;
        public static NavCodeAnalysis.NavTypeKind ControlAddIn => _controlAddIn.Value;
        public static NavCodeAnalysis.NavTypeKind CurrPage => _currPage.Value;
        public static NavCodeAnalysis.NavTypeKind Decimal => _decimal.Value;
        public static NavCodeAnalysis.NavTypeKind Dialog => _dialog.Value;
        public static NavCodeAnalysis.NavTypeKind DotNet => _dotNet.Value;
        public static NavCodeAnalysis.NavTypeKind DataTransfer => _dataTransfer.Value;
        public static NavCodeAnalysis.NavTypeKind Duration => _duration.Value;
        public static NavCodeAnalysis.NavTypeKind Enum => _enum.Value;
        public static NavCodeAnalysis.NavTypeKind ErrorInfo => _errorInfo.Value;
        public static NavCodeAnalysis.NavTypeKind FieldRef => _fieldRef.Value;
        public static NavCodeAnalysis.NavTypeKind FilterPageBuilder => _filterPageBuilder.Value;
        public static NavCodeAnalysis.NavTypeKind Guid => _guid.Value;
        public static NavCodeAnalysis.NavTypeKind HttpHeaders => _httpHeaders.Value;
        public static NavCodeAnalysis.NavTypeKind HttpClient => _httpClient.Value;
        public static NavCodeAnalysis.NavTypeKind Integer => _integer.Value;
        public static NavCodeAnalysis.NavTypeKind Interface => _interface.Value;
        public static NavCodeAnalysis.NavTypeKind Joker => _joker.Value;
        public static NavCodeAnalysis.NavTypeKind Label => _label.Value;
        public static NavCodeAnalysis.NavTypeKind List => _list.Value;
        public static NavCodeAnalysis.NavTypeKind Media => _media.Value;
        public static NavCodeAnalysis.NavTypeKind MediaSet => _mediaSet.Value;
        public static NavCodeAnalysis.NavTypeKind None => _none.Value;
        public static NavCodeAnalysis.NavTypeKind Notification => _notification.Value;
        public static NavCodeAnalysis.NavTypeKind Option => _option.Value;
        public static NavCodeAnalysis.NavTypeKind MethodReference => _methodReference.Value;
        public static NavCodeAnalysis.NavTypeKind Page => _page.Value;
        public static NavCodeAnalysis.NavTypeKind PageExtension => _pageExtension.Value;
        public static NavCodeAnalysis.NavTypeKind Query => _query.Value;
        public static NavCodeAnalysis.NavTypeKind Record => _record.Value;
        public static NavCodeAnalysis.NavTypeKind RecordId => _recordId.Value;
        public static NavCodeAnalysis.NavTypeKind RecordRef => _recordRef.Value;
        public static NavCodeAnalysis.NavTypeKind Report => _report.Value;
        public static NavCodeAnalysis.NavTypeKind SecretText => _secretText.Value;
        public static NavCodeAnalysis.NavTypeKind String => _string.Value;
        public static NavCodeAnalysis.NavTypeKind TableExtension => _tableExtension.Value;
        public static NavCodeAnalysis.NavTypeKind TableFilter => _tableFilter.Value;
        public static NavCodeAnalysis.NavTypeKind TestPage => _testPage.Value;
        public static NavCodeAnalysis.NavTypeKind Text => _text.Value;
        public static NavCodeAnalysis.NavTypeKind Variant => _variant.Value;
        public static NavCodeAnalysis.NavTypeKind XmlPort => _xmlPort.Value;
    }

    /// <summary>
    /// OccurrenceKind enum values
    /// </summary>
    public static class ObsoleteStateKind
    {
        private static readonly Lazy<NavCodeAnalysis.ObsoleteStateKind> _no =
            new(() => ParseEnum<NavCodeAnalysis.ObsoleteStateKind>(nameof(NavCodeAnalysis.ObsoleteStateKind.No)));

        public static NavCodeAnalysis.ObsoleteStateKind No => _no.Value;

    }
    /// <summary>
    /// OperationKind enum values
    /// </summary>
    public static class OperationKind
    {
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _assignmentStatement =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.AssignmentStatement)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _binaryOperatorExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.BinaryOperatorExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _compoundAssignmentStatement =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>("CompoundAssignmentStatement"));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _conditionalExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>("ConditionalExpression"));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _conversionExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.ConversionExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _emptyStatement =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.EmptyStatement)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _exitStatement =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.ExitStatement)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _expressionStatement =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.ExpressionStatement)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _fieldAccess =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.FieldAccess)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _globalReferenceExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.GlobalReferenceExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _invocationExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.InvocationExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _literalExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.LiteralExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _localReferenceExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.LocalReferenceExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _parameterReferenceExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.ParameterReferenceExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _returnValueReferenceExpression =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.ReturnValueReferenceExpression)));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _thisReference =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>("ThisReference"));
        private static readonly Lazy<NavCodeAnalysis.OperationKind> _xmlPortDataItemAccess =
            new(() => ParseEnum<NavCodeAnalysis.OperationKind>(nameof(NavCodeAnalysis.OperationKind.XmlPortDataItemAccess)));

        public static NavCodeAnalysis.OperationKind AssignmentStatement => _assignmentStatement.Value;
        public static NavCodeAnalysis.OperationKind BinaryOperatorExpression => _binaryOperatorExpression.Value;
        public static NavCodeAnalysis.OperationKind CompoundAssignmentStatement => _compoundAssignmentStatement.Value;
        public static NavCodeAnalysis.OperationKind ConditionalExpression => _conditionalExpression.Value;
        public static NavCodeAnalysis.OperationKind ConversionExpression => _conversionExpression.Value;
        public static NavCodeAnalysis.OperationKind EmptyStatement => _emptyStatement.Value;
        public static NavCodeAnalysis.OperationKind ExitStatement => _exitStatement.Value;
        public static NavCodeAnalysis.OperationKind ExpressionStatement => _expressionStatement.Value;
        public static NavCodeAnalysis.OperationKind FieldAccess => _fieldAccess.Value;
        public static NavCodeAnalysis.OperationKind GlobalReferenceExpression => _globalReferenceExpression.Value;
        public static NavCodeAnalysis.OperationKind InvocationExpression => _invocationExpression.Value;
        public static NavCodeAnalysis.OperationKind LiteralExpression => _literalExpression.Value;
        public static NavCodeAnalysis.OperationKind LocalReferenceExpression => _localReferenceExpression.Value;
        public static NavCodeAnalysis.OperationKind ParameterReferenceExpression => _parameterReferenceExpression.Value;
        public static NavCodeAnalysis.OperationKind ReturnValueReferenceExpression => _returnValueReferenceExpression.Value;
        public static NavCodeAnalysis.OperationKind ThisReference => _thisReference.Value;
        public static NavCodeAnalysis.OperationKind XmlPortDataItemAccess => _xmlPortDataItemAccess.Value;
    }

    /// <summary>
    /// PageActionScopeKind enum values
    /// </summary>
    public static class PageActionScopeKind
    {
        private static readonly Lazy<NavCodeAnalysis.PageActionScopeKind> _repeater =
            new(() => ParseEnum<NavCodeAnalysis.PageActionScopeKind>(nameof(NavCodeAnalysis.PageActionScopeKind.Repeater)));

        public static NavCodeAnalysis.PageActionScopeKind Repeater => _repeater.Value;
    }
    /// <summary>
    /// PageTypeKind enum values
    /// </summary>
    public static class PageTypeKind
    {
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _api =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.API)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _card =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.Card)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _cardPart =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.CardPart)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _document =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.Document)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _headlinePart =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.HeadlinePart)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _list =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.List)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _listPart =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.ListPart)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _listPlus =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.ListPlus)));
        private static readonly Lazy<NavCodeAnalysis.PageTypeKind> _worksheet =
            new(() => ParseEnum<NavCodeAnalysis.PageTypeKind>(nameof(NavCodeAnalysis.PageTypeKind.Worksheet)));

        public static NavCodeAnalysis.PageTypeKind API => _api.Value;
        public static NavCodeAnalysis.PageTypeKind Card => _card.Value;
        public static NavCodeAnalysis.PageTypeKind CardPart => _cardPart.Value;
        public static NavCodeAnalysis.PageTypeKind Document => _document.Value;
        public static NavCodeAnalysis.PageTypeKind HeadlinePart => _headlinePart.Value;
        public static NavCodeAnalysis.PageTypeKind List => _list.Value;
        public static NavCodeAnalysis.PageTypeKind ListPart => _listPart.Value;
        public static NavCodeAnalysis.PageTypeKind ListPlus => _listPlus.Value;
        public static NavCodeAnalysis.PageTypeKind Worksheet => _worksheet.Value;
    }

    /// <summary>
    /// QueryTypeKind enum values
    /// </summary>
    public static class QueryTypeKind
    {
        private static readonly Lazy<NavCodeAnalysis.QueryTypeKind> _api =
            new(() => ParseEnum<NavCodeAnalysis.QueryTypeKind>(nameof(NavCodeAnalysis.QueryTypeKind.API)));

        public static NavCodeAnalysis.QueryTypeKind API => _api.Value;
    }
    /// <summary>
    /// PropertyKind enum values
    /// </summary>
    public static class PropertyKind
    {
        public static readonly Lazy<ImmutableDictionary<string, string>> CanonicalNames =
            CreateEnumDictionary<NavCodeAnalysis.PropertyKind>();

        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _aboutText =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AboutText)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _aboutTextMl =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AboutTextML)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _aboutTitle =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AboutTitle)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _aboutTitleMl =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AboutTitleML)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _access =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Access)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _accessByPermission =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AccessByPermission)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _assignable =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Assignable)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _allowInCustomizations =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AllowInCustomizations)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _applicationArea =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ApplicationArea)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _autoIncrement =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AutoIncrement)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _autoReplace =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AutoReplace)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _autoSave =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AutoSave)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _autoUpdate =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.AutoUpdate)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _caption =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Caption)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _captionClass =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.CaptionClass)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _captionMl =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.CaptionML)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _dataClassification =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.DataClassification)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _dataPerCompany =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.DataPerCompany)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _direction =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Direction)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _drillDownPageId =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.DrillDownPageId)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _editable =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Editable)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _enabled =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Enabled)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _extensible =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Extensible)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _inherentPermissions =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.InherentPermissions)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _lookupPageId =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.LookupPageId)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _notBlank =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.NotBlank)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _obsoleteState =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ObsoleteState)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _oDataKeyFields =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ODataKeyFields)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _optionCaption =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.OptionCaption)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _permissions =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Permissions)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _runObject =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.RunObject)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _scope =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Scope)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _showAs =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ShowAs)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _showCaption =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ShowCaption)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _singleInstance =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.SingleInstance)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _sourceTable =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.SourceTable)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _summary =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Summary)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _sourceTableTemporary =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.SourceTableTemporary)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _subtype =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.Subtype)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _tableRelation =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.TableRelation)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _testPermissions =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.TestPermissions)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _toolTip =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ToolTip)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _toolTipMl =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.ToolTipML)));
        private static readonly Lazy<NavCodeAnalysis.PropertyKind> _useTemporary =
            new(() => ParseEnum<NavCodeAnalysis.PropertyKind>(nameof(NavCodeAnalysis.PropertyKind.UseTemporary)));

        public static NavCodeAnalysis.PropertyKind AboutText => _aboutText.Value;
        public static NavCodeAnalysis.PropertyKind AboutTextML => _aboutTextMl.Value;
        public static NavCodeAnalysis.PropertyKind AboutTitle => _aboutTitle.Value;
        public static NavCodeAnalysis.PropertyKind AboutTitleML => _aboutTitleMl.Value;
        public static NavCodeAnalysis.PropertyKind Access => _access.Value;
        public static NavCodeAnalysis.PropertyKind AccessByPermission => _accessByPermission.Value;
        public static NavCodeAnalysis.PropertyKind Assignable => _assignable.Value;
        public static NavCodeAnalysis.PropertyKind AllowInCustomizations => _allowInCustomizations.Value;
        public static NavCodeAnalysis.PropertyKind ApplicationArea => _applicationArea.Value;
        public static NavCodeAnalysis.PropertyKind AutoIncrement => _autoIncrement.Value;
        public static NavCodeAnalysis.PropertyKind AutoReplace => _autoReplace.Value;
        public static NavCodeAnalysis.PropertyKind AutoSave => _autoSave.Value;
        public static NavCodeAnalysis.PropertyKind AutoUpdate => _autoUpdate.Value;
        public static NavCodeAnalysis.PropertyKind Caption => _caption.Value;
        public static NavCodeAnalysis.PropertyKind CaptionClass => _captionClass.Value;
        public static NavCodeAnalysis.PropertyKind CaptionML => _captionMl.Value;
        public static NavCodeAnalysis.PropertyKind DataClassification => _dataClassification.Value;
        public static NavCodeAnalysis.PropertyKind DataPerCompany => _dataPerCompany.Value;
        public static NavCodeAnalysis.PropertyKind Direction => _direction.Value;
        public static NavCodeAnalysis.PropertyKind DrillDownPageId => _drillDownPageId.Value;
        public static NavCodeAnalysis.PropertyKind Editable => _editable.Value;
        public static NavCodeAnalysis.PropertyKind Enabled => _enabled.Value;
        public static NavCodeAnalysis.PropertyKind Extensible => _extensible.Value;
        public static NavCodeAnalysis.PropertyKind InherentPermissions => _inherentPermissions.Value;
        public static NavCodeAnalysis.PropertyKind LookupPageId => _lookupPageId.Value;
        public static NavCodeAnalysis.PropertyKind NotBlank => _notBlank.Value;
        public static NavCodeAnalysis.PropertyKind ObsoleteState => _obsoleteState.Value;
        public static NavCodeAnalysis.PropertyKind ODataKeyFields => _oDataKeyFields.Value;
        public static NavCodeAnalysis.PropertyKind OptionCaption => _optionCaption.Value;
        public static NavCodeAnalysis.PropertyKind Permissions => _permissions.Value;
        public static NavCodeAnalysis.PropertyKind RunObject => _runObject.Value;
        public static NavCodeAnalysis.PropertyKind Scope => _scope.Value;
        public static NavCodeAnalysis.PropertyKind ShowAs => _showAs.Value;
        public static NavCodeAnalysis.PropertyKind ShowCaption => _showCaption.Value;
        public static NavCodeAnalysis.PropertyKind SingleInstance => _singleInstance.Value;
        public static NavCodeAnalysis.PropertyKind SourceTable => _sourceTable.Value;
        public static NavCodeAnalysis.PropertyKind SourceTableTemporary => _sourceTableTemporary.Value;
        public static NavCodeAnalysis.PropertyKind Summary => _summary.Value;
        public static NavCodeAnalysis.PropertyKind Subtype => _subtype.Value;
        public static NavCodeAnalysis.PropertyKind TableRelation => _tableRelation.Value;
        public static NavCodeAnalysis.PropertyKind TestPermissions => _testPermissions.Value;
        public static NavCodeAnalysis.PropertyKind ToolTip => _toolTip.Value;
        public static NavCodeAnalysis.PropertyKind ToolTipML => _toolTipMl.Value;
        public static NavCodeAnalysis.PropertyKind UseTemporary => _useTemporary.Value;
    }

    /// <summary>
    /// PermissionObjectKind enum values
    /// </summary>
    public static class PermissionObjectKind
    {
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _codeunit =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Codeunit)));
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _page =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Page)));
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _query =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Query)));
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _report =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Report)));
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _table =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Table)));
        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _tableData =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.TableData)));

        private static readonly Lazy<NavCodeAnalysis.PermissionObjectKind> _xmlport =
            new(() => ParseEnum<NavCodeAnalysis.PermissionObjectKind>(nameof(NavCodeAnalysis.PermissionObjectKind.Xmlport)));

        public static NavCodeAnalysis.PermissionObjectKind Codeunit => _codeunit.Value;
        public static NavCodeAnalysis.PermissionObjectKind Page => _page.Value;
        public static NavCodeAnalysis.PermissionObjectKind Query => _query.Value;
        public static NavCodeAnalysis.PermissionObjectKind Report => _report.Value;
        public static NavCodeAnalysis.PermissionObjectKind Table => _table.Value;
        public static NavCodeAnalysis.PermissionObjectKind TableData => _tableData.Value;
        public static NavCodeAnalysis.PermissionObjectKind Xmlport => _xmlport.Value;
    }
    /// <summary>
    /// ShowAsKind enum values
    /// </summary>
    public static class ShowAsKind
    {
        private static readonly Lazy<NavCodeAnalysis.ShowAsKind> _splitButton =
            new(() => ParseEnum<NavCodeAnalysis.ShowAsKind>(nameof(NavCodeAnalysis.ShowAsKind.SplitButton)));

        public static NavCodeAnalysis.ShowAsKind SplitButton => _splitButton.Value;
    }
    /// <summary>
    /// StyleKind enum values
    /// </summary>
    public static class StyleKind
    {
        public static readonly Lazy<ImmutableDictionary<string, string>> CanonicalNames =
            CreateEnumDictionary<NavCodeAnalysis.StyleKind>();
    }
    /// <summary>
    /// TestPermissionsKind enum values
    /// </summary>
    public static class TestPermissionsKind
    {
        private static readonly Lazy<NavCodeAnalysis.TestPermissionsKind> _disabled =
            new(() => ParseEnum<NavCodeAnalysis.TestPermissionsKind>(nameof(NavCodeAnalysis.TestPermissionsKind.Disabled)));

        public static NavCodeAnalysis.TestPermissionsKind Disabled => _disabled.Value;
    }
    /// <summary>
    /// TableTypeKind enum values
    /// </summary>
    public static class TableTypeKind
    {
        private static readonly Lazy<NavCodeAnalysis.TableTypeKind> _cds =
            new(() => ParseEnum<NavCodeAnalysis.TableTypeKind>(nameof(NavCodeAnalysis.TableTypeKind.CDS)));
        private static readonly Lazy<NavCodeAnalysis.TableTypeKind> _normal =
            new(() => ParseEnum<NavCodeAnalysis.TableTypeKind>(nameof(NavCodeAnalysis.TableTypeKind.Normal)));

        private static readonly Lazy<NavCodeAnalysis.TableTypeKind> _temporary =
            new(() => ParseEnum<NavCodeAnalysis.TableTypeKind>(nameof(NavCodeAnalysis.TableTypeKind.Temporary)));

        public static NavCodeAnalysis.TableTypeKind CDS => _cds.Value;
        public static NavCodeAnalysis.TableTypeKind Normal => _normal.Value;
        public static NavCodeAnalysis.TableTypeKind Temporary => _temporary.Value;
    }
    /// <summary>
    /// XmlPortSourceTypeKind enum values
    /// </summary>
    public static class XmlPortSourceTypeKind
    {
        private static readonly Lazy<NavCodeAnalysis.XmlPortSourceTypeKind> _table =
            new(() => ParseEnum<NavCodeAnalysis.XmlPortSourceTypeKind>(nameof(NavCodeAnalysis.XmlPortSourceTypeKind.Table)));

        public static NavCodeAnalysis.XmlPortSourceTypeKind Table => _table.Value;
    }
    /// <summary>
    /// SymbolKind enum values
    /// </summary>
    public static class SymbolKind
    {
        // default(SymbolKind) is Module (0): a member missing from the loaded SDK must not resolve to it,
        // or a RegisterSymbolAction on that member fires for the module symbol (issue #365). Undefined (-1)
        // is unusable too: AnalyzerDriverBase.MakeSymbolActionsByKind indexes a list by (int)kind and throws
        // on a negative value. It skips any kind above the loaded enum's maximum, so an out-of-range value
        // is the SDK-sanctioned "unknown kind": never bucketed, never matched by Kinds.Contains(symbol.Kind).
        private const NavCodeAnalysis.SymbolKind Unresolved = (NavCodeAnalysis.SymbolKind)int.MaxValue;

        private static NavCodeAnalysis.SymbolKind Parse(string name) =>
            ParseEnum(name, Unresolved);

        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _action =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Action)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _change =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Change)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _class =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Class)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _codeunit =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Codeunit)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _control =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Control)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _controlAddIn =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ControlAddIn)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _entitlement =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Entitlement)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _enum =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Enum)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _enumExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.EnumExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _enumValue =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.EnumValue)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _field =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Field)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _fieldGroup =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.FieldGroup)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _globalVariable =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.GlobalVariable)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _interface =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Interface)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _localVariable =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.LocalVariable)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _method =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Method)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _module =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Module)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _namedType =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.NamedType)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _page =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Page)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _pageCustomization =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.PageCustomization)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _pageExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.PageExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _permissionSet =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.PermissionSet)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _permissionSetExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.PermissionSetExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _profile =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Profile)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _profileExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ProfileExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _query =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Query)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _queryColumn =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.QueryColumn)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _queryDataItem =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.QueryDataItem)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _queryFilter =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.QueryFilter)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _report =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Report)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _reportColumn =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReportColumn)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _reportDataItem =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReportDataItem)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _reportExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReportExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _reportLabel =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReportLabel)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _reportLayout =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReportLayout)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _requestPage =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.RequestPage)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _requestPageExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.RequestPageExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _returnValue =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.ReturnValue)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _table =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Table)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _tableExtension =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.TableExtension)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _undefined =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.Undefined)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _view =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.View)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _xmlPort =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.XmlPort)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _xmlPortNode =
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.XmlPortNode)));
        private static readonly Lazy<NavCodeAnalysis.SymbolKind> _analysisView =
#if !NET11_0_OR_GREATER
            new(() => Parse("AnalysisView"));
#else
            new(() => Parse(nameof(NavCodeAnalysis.SymbolKind.AnalysisView)));
#endif

        public static NavCodeAnalysis.SymbolKind Action => _action.Value;
        public static NavCodeAnalysis.SymbolKind Change => _change.Value;
        public static NavCodeAnalysis.SymbolKind Class => _class.Value;
        public static NavCodeAnalysis.SymbolKind Codeunit => _codeunit.Value;
        public static NavCodeAnalysis.SymbolKind ControlAddIn => _controlAddIn.Value;
        public static NavCodeAnalysis.SymbolKind Control => _control.Value;
        public static NavCodeAnalysis.SymbolKind Entitlement => _entitlement.Value;
        public static NavCodeAnalysis.SymbolKind Enum => _enum.Value;
        public static NavCodeAnalysis.SymbolKind EnumExtension => _enumExtension.Value;
        public static NavCodeAnalysis.SymbolKind EnumValue => _enumValue.Value;
        public static NavCodeAnalysis.SymbolKind Field => _field.Value;
        public static NavCodeAnalysis.SymbolKind FieldGroup => _fieldGroup.Value;
        public static NavCodeAnalysis.SymbolKind GlobalVariable => _globalVariable.Value;
        public static NavCodeAnalysis.SymbolKind Interface => _interface.Value;
        public static NavCodeAnalysis.SymbolKind LocalVariable => _localVariable.Value;
        public static NavCodeAnalysis.SymbolKind Method => _method.Value;
        public static NavCodeAnalysis.SymbolKind Module => _module.Value;
        public static NavCodeAnalysis.SymbolKind NamedType => _namedType.Value;
        public static NavCodeAnalysis.SymbolKind Page => _page.Value;
        public static NavCodeAnalysis.SymbolKind PageCustomization => _pageCustomization.Value;
        public static NavCodeAnalysis.SymbolKind PageExtension => _pageExtension.Value;
        public static NavCodeAnalysis.SymbolKind PermissionSet => _permissionSet.Value;
        public static NavCodeAnalysis.SymbolKind PermissionSetExtension => _permissionSetExtension.Value;
        public static NavCodeAnalysis.SymbolKind Profile => _profile.Value;
        public static NavCodeAnalysis.SymbolKind ProfileExtension => _profileExtension.Value;
        public static NavCodeAnalysis.SymbolKind Query => _query.Value;
        public static NavCodeAnalysis.SymbolKind QueryColumn => _queryColumn.Value;
        public static NavCodeAnalysis.SymbolKind QueryDataItem => _queryDataItem.Value;
        public static NavCodeAnalysis.SymbolKind QueryFilter => _queryFilter.Value;
        public static NavCodeAnalysis.SymbolKind Report => _report.Value;
        public static NavCodeAnalysis.SymbolKind ReportColumn => _reportColumn.Value;
        public static NavCodeAnalysis.SymbolKind ReportDataItem => _reportDataItem.Value;
        public static NavCodeAnalysis.SymbolKind ReportExtension => _reportExtension.Value;
        public static NavCodeAnalysis.SymbolKind ReportLabel => _reportLabel.Value;
        public static NavCodeAnalysis.SymbolKind ReportLayout => _reportLayout.Value;
        public static NavCodeAnalysis.SymbolKind RequestPage => _requestPage.Value;
        public static NavCodeAnalysis.SymbolKind RequestPageExtension => _requestPageExtension.Value;
        public static NavCodeAnalysis.SymbolKind ReturnValue => _returnValue.Value;
        public static NavCodeAnalysis.SymbolKind Table => _table.Value;
        public static NavCodeAnalysis.SymbolKind TableExtension => _tableExtension.Value;
        public static NavCodeAnalysis.SymbolKind Undefined => _undefined.Value;
        public static NavCodeAnalysis.SymbolKind View => _view.Value;
        public static NavCodeAnalysis.SymbolKind XmlPort => _xmlPort.Value;
        public static NavCodeAnalysis.SymbolKind XmlPortNode => _xmlPortNode.Value;
        public static NavCodeAnalysis.SymbolKind AnalysisView => _analysisView.Value;
    }

    /// <summary>
    /// SyntaxKind enum values
    /// </summary>
    public static class SyntaxKind
    {
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _argumentList =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ArgumentList)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _arrayIndexExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ArrayIndexExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _assignmentStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.AssignmentStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _attributeArgumentList =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.AttributeArgumentList)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _block =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Block)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _booleanLiteralValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.BooleanLiteralValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _bracketedArgumentList =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.BracketedArgumentList)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _caseLine =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CaseLine)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _caseStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CaseStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _closeBraceToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CloseBraceToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _closeParenToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CloseParenToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _commentTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CommentTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _codeunitKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CodeunitKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _codeunitObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CodeunitObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _conditionalExpression =
#if NETSTANDARD2_1 || NET8_0
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("ConditionalExpression"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ConditionalExpression)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _continueKeyword =
#if NETSTANDARD2_1 || NET8_0
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("ContinueKeyword"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ContinueKeyword)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _controlAddInObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ControlAddInObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _commaSeparatedIdentifierEqualsLiteralList =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CommaSeparatedIdentifierEqualsLiteralList)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _commaSeparatedIdentifierEqualsStringList =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CommaSeparatedIdentifierEqualsStringList)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _commaToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.CommaToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _colonColonToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ColonColonToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _colonToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ColonToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _dataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.DataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _dotToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.DotToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _elifKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ElifKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _emptyProperty =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EmptyProperty)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _equalsExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EqualsExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _equalsToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EqualsToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _greaterThanExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GreaterThanExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _greaterThanOrEqualExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GreaterThanOrEqualExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _greaterThanToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GreaterThanToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _greaterThanEqualsToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GreaterThanEqualsToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lessThanExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LessThanExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lessThanOrEqualExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LessThanOrEqualExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lessThanToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LessThanToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lessThanEqualsToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LessThanEqualsToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _endOfLineTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EndOfLineTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _enumExtensionType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EnumExtensionType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _enumDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EnumDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _enumType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EnumType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _enumValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EnumValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _entitlement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Entitlement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _eventDeclaration =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EventDeclaration)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _exitStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ExitStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _expressionStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ExpressionStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _falseKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.FalseKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _fieldKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.FieldKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _forKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ForKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _forEachKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ForEachKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _forEachStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ForEachStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _forStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ForStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _field =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Field)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _fieldGroup =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.FieldGroup)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _genericDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GenericDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _globalVarSection =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.GlobalVarSection)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _identifierName =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.IdentifierName)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _identifierEqualsLiteral =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.IdentifierEqualsLiteral)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _identifierToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.IdentifierToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _ifKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.IfKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _ifStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.IfStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _interface =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Interface)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _internalKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.InternalKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _int32LiteralToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Int32LiteralToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _int32SignedLiteralValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Int32SignedLiteralValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _inListExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.InListExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _invocationExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.InvocationExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _key =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Key)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _labelKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LabelKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageAction =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageAction)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageField =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageField)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageGroup =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageGroup)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _label =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Label)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _labelDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LabelDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lengthDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LengthDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _lineCommentTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LineCommentTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _literalAttributeArgument =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LiteralAttributeArgument)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _literalExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LiteralExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _localKeyword =
           new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LocalKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _logicalAndExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LogicalAndExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _logicalOrExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LogicalOrExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _logicalXorExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.LogicalXorExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _memberAccessExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.MemberAccessExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _memberAttribute =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.MemberAttribute)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _methodDeclaration =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.MethodDeclaration)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _multiLineDocumentationCommentTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.MultiLineDocumentationCommentTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _none =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.None)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _notEqualsExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.NotEqualsExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _notEqualsToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.NotEqualsToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _notKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.NotKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _objectId =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ObjectId)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _objectNameReference =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ObjectNameReference)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _objectReference =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ObjectReference)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _openBraceToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.OpenBraceToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _openParenToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.OpenParenToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _optionAccessExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.OptionAccessExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _optionDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.OptionDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageCustomAction =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageCustomAction)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageCustomizationObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageCustomizationObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageExtensionObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageExtensionObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageLabel =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageLabel)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pagePart =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PagePart)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageSystemAction =
#if NETSTANDARD2_1 || NET8_0
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("PageSystemAction"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageSystemAction)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageSystemPart =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageSystemPart)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageView =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageView)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageAnalysisView =
#if !NET11_0_OR_GREATER
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("PageAnalysisView"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageAnalysisView)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageAnalysisViewList =
#if !NET11_0_OR_GREATER
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("PageAnalysisViewList"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageAnalysisViewList)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageExtensionAnalysisViewList =
#if !NET11_0_OR_GREATER
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("PageExtensionAnalysisViewList"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageExtensionAnalysisViewList)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _analysisViewAddChange =
#if !NET11_0_OR_GREATER
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("AnalysisViewAddChange"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.AnalysisViewAddChange)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _analysisViewModifyChange =
#if !NET11_0_OR_GREATER
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>("AnalysisViewModifyChange"));
#else
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.AnalysisViewModifyChange)));
#endif
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageActionArea =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageActionArea)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageActionGroup =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageActionGroup)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageActionSeparator =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageActionSeparator)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pageArea =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PageArea)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _parenthesizedExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ParenthesizedExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _parameter =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Parameter)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _whiteSpaceTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.WhiteSpaceTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _disableKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.DisableKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _pragmaWarningDirectiveTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PragmaWarningDirectiveTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _regionDirectiveTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.RegionDirectiveTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _endRegionDirectiveTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.EndRegionDirectiveTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _permissionPropertyValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PermissionPropertyValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _permissionSet =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PermissionSet)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _permissionSetExtension =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PermissionSetExtension)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _permissionValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PermissionValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _profileExtensionObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ProfileExtensionObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _profileObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ProfileObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _property =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.Property)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _propertyName =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.PropertyName)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _qualifiedName =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QualifiedName)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _queryColumn =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QueryColumn)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _queryDataItem =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QueryDataItem)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _queryFilter =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QueryFilter)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _queryObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QueryObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _queryKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.QueryKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _repeatStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.RepeatStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _returnValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReturnValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _rangeExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.RangeExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportColumn =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportColumn)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportDataItem =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportDataItem)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportExtensionObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportExtensionObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportLabel =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportLabel)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportLayout =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportLayout)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _reportObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.ReportObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _requestPage =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.RequestPage)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _semicolonToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.SemicolonToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _stringLiteralToken =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.StringLiteralToken)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _stringLiteralValue =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.StringLiteralValue)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _singleLineDocumentationCommentTrivia =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.SingleLineDocumentationCommentTrivia)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _subtypedDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.SubtypedDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _systemKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.SystemKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _tableDataKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TableDataKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _tableExtensionObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TableExtensionObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _tableKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TableKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _tableObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TableObject)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _textConstDataType =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TextConstDataType)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _triggerDeclaration =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TriggerDeclaration)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _trueKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.TrueKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _unaryEqualsFilterExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.UnaryEqualsFilterExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _unaryNotExpression =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.UnaryNotExpression)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _untilKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.UntilKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _varKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.VarKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _varSection =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.VarSection)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _whileKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.WhileKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _whileStatement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.WhileStatement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _xmlElement =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.XmlElement)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _xmlNameAttribute =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.XmlNameAttribute)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _xmlPortKeyword =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.XmlPortKeyword)));
        private static readonly Lazy<NavCodeAnalysis.SyntaxKind> _xmlPortObject =
            new(() => ParseEnum<NavCodeAnalysis.SyntaxKind>(nameof(NavCodeAnalysis.SyntaxKind.XmlPortObject)));

        public static NavCodeAnalysis.SyntaxKind ArgumentList => _argumentList.Value;
        public static NavCodeAnalysis.SyntaxKind ArrayIndexExpression => _arrayIndexExpression.Value;
        public static NavCodeAnalysis.SyntaxKind AssignmentStatement => _assignmentStatement.Value;
        public static NavCodeAnalysis.SyntaxKind AttributeArgumentList => _attributeArgumentList.Value;
        public static NavCodeAnalysis.SyntaxKind Block => _block.Value;
        public static NavCodeAnalysis.SyntaxKind BooleanLiteralValue => _booleanLiteralValue.Value;
        public static NavCodeAnalysis.SyntaxKind BracketedArgumentList => _bracketedArgumentList.Value;
        public static NavCodeAnalysis.SyntaxKind CaseLine => _caseLine.Value;
        public static NavCodeAnalysis.SyntaxKind CaseStatement => _caseStatement.Value;
        public static NavCodeAnalysis.SyntaxKind CloseBraceToken => _closeBraceToken.Value;
        public static NavCodeAnalysis.SyntaxKind CloseParenToken => _closeParenToken.Value;
        public static NavCodeAnalysis.SyntaxKind CommentTrivia => _commentTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind CodeunitKeyword => _codeunitKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind CodeunitObject => _codeunitObject.Value;
        public static NavCodeAnalysis.SyntaxKind ConditionalExpression => _conditionalExpression.Value;
        public static NavCodeAnalysis.SyntaxKind ContinueKeyword => _continueKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ControlAddInObject => _controlAddInObject.Value;
        public static NavCodeAnalysis.SyntaxKind CommaSeparatedIdentifierEqualsLiteralList => _commaSeparatedIdentifierEqualsLiteralList.Value;
        public static NavCodeAnalysis.SyntaxKind CommaSeparatedIdentifierEqualsStringList => _commaSeparatedIdentifierEqualsStringList.Value;
        public static NavCodeAnalysis.SyntaxKind CommaToken => _commaToken.Value;
        public static NavCodeAnalysis.SyntaxKind ColonToken => _colonToken.Value;
        public static NavCodeAnalysis.SyntaxKind ColonColonToken => _colonColonToken.Value;
        public static NavCodeAnalysis.SyntaxKind DataType => _dataType.Value;
        public static NavCodeAnalysis.SyntaxKind DotToken => _dotToken.Value;
        public static NavCodeAnalysis.SyntaxKind ElifKeyword => _elifKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind EmptyProperty => _emptyProperty.Value;
        public static NavCodeAnalysis.SyntaxKind EqualsExpression => _equalsExpression.Value;
        public static NavCodeAnalysis.SyntaxKind EqualsToken => _equalsToken.Value;
        public static NavCodeAnalysis.SyntaxKind GreaterThanExpression => _greaterThanExpression.Value;
        public static NavCodeAnalysis.SyntaxKind GreaterThanOrEqualExpression => _greaterThanOrEqualExpression.Value;
        public static NavCodeAnalysis.SyntaxKind GreaterThanToken => _greaterThanToken.Value;
        public static NavCodeAnalysis.SyntaxKind GreaterThanEqualsToken => _greaterThanEqualsToken.Value;
        public static NavCodeAnalysis.SyntaxKind LessThanExpression => _lessThanExpression.Value;
        public static NavCodeAnalysis.SyntaxKind LessThanOrEqualExpression => _lessThanOrEqualExpression.Value;
        public static NavCodeAnalysis.SyntaxKind LessThanToken => _lessThanToken.Value;
        public static NavCodeAnalysis.SyntaxKind LessThanEqualsToken => _lessThanEqualsToken.Value;
        public static NavCodeAnalysis.SyntaxKind EndOfLineTrivia => _endOfLineTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind EnumExtensionType => _enumExtensionType.Value;
        public static NavCodeAnalysis.SyntaxKind EnumDataType => _enumDataType.Value;
        public static NavCodeAnalysis.SyntaxKind EnumType => _enumType.Value;
        public static NavCodeAnalysis.SyntaxKind EnumValue => _enumValue.Value;
        public static NavCodeAnalysis.SyntaxKind Entitlement => _entitlement.Value;
        public static NavCodeAnalysis.SyntaxKind EventDeclaration => _eventDeclaration.Value;
        public static NavCodeAnalysis.SyntaxKind ExitStatement => _exitStatement.Value;
        public static NavCodeAnalysis.SyntaxKind ExpressionStatement => _expressionStatement.Value;
        public static NavCodeAnalysis.SyntaxKind FalseKeyword => _falseKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind FieldKeyword => _fieldKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ForKeyword => _forKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ForEachKeyword => _forEachKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ForEachStatement => _forEachStatement.Value;
        public static NavCodeAnalysis.SyntaxKind ForStatement => _forStatement.Value;
        public static NavCodeAnalysis.SyntaxKind Field => _field.Value;
        public static NavCodeAnalysis.SyntaxKind FieldGroup => _fieldGroup.Value;
        public static NavCodeAnalysis.SyntaxKind GenericDataType => _genericDataType.Value;
        public static NavCodeAnalysis.SyntaxKind GlobalVarSection => _globalVarSection.Value;
        public static NavCodeAnalysis.SyntaxKind IdentifierName => _identifierName.Value;
        public static NavCodeAnalysis.SyntaxKind IdentifierEqualsLiteral => _identifierEqualsLiteral.Value;
        public static NavCodeAnalysis.SyntaxKind IdentifierToken => _identifierToken.Value;
        public static NavCodeAnalysis.SyntaxKind IfKeyword => _ifKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind IfStatement => _ifStatement.Value;
        public static NavCodeAnalysis.SyntaxKind Interface => _interface.Value;
        public static NavCodeAnalysis.SyntaxKind InternalKeyword => _internalKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind Int32LiteralToken => _int32LiteralToken.Value;
        public static NavCodeAnalysis.SyntaxKind Int32SignedLiteralValue => _int32SignedLiteralValue.Value;
        public static NavCodeAnalysis.SyntaxKind InListExpression => _inListExpression.Value;
        public static NavCodeAnalysis.SyntaxKind InvocationExpression => _invocationExpression.Value;
        public static NavCodeAnalysis.SyntaxKind Key => _key.Value;
        public static NavCodeAnalysis.SyntaxKind LabelKeyword => _labelKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind PageAction => _pageAction.Value;
        public static NavCodeAnalysis.SyntaxKind PageField => _pageField.Value;
        public static NavCodeAnalysis.SyntaxKind PageGroup => _pageGroup.Value;
        public static NavCodeAnalysis.SyntaxKind Label => _label.Value;
        public static NavCodeAnalysis.SyntaxKind LabelDataType => _labelDataType.Value;
        public static NavCodeAnalysis.SyntaxKind LengthDataType => _lengthDataType.Value;
        public static NavCodeAnalysis.SyntaxKind LineCommentTrivia => _lineCommentTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind LiteralAttributeArgument => _literalAttributeArgument.Value;
        public static NavCodeAnalysis.SyntaxKind LiteralExpression => _literalExpression.Value;
        public static NavCodeAnalysis.SyntaxKind LocalKeyword => _localKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind LogicalAndExpression => _logicalAndExpression.Value;
        public static NavCodeAnalysis.SyntaxKind LogicalOrExpression => _logicalOrExpression.Value;
        public static NavCodeAnalysis.SyntaxKind LogicalXorExpression => _logicalXorExpression.Value;
        public static NavCodeAnalysis.SyntaxKind MemberAccessExpression => _memberAccessExpression.Value;
        public static NavCodeAnalysis.SyntaxKind MemberAttribute => _memberAttribute.Value;
        public static NavCodeAnalysis.SyntaxKind MethodDeclaration => _methodDeclaration.Value;
        public static NavCodeAnalysis.SyntaxKind MultiLineDocumentationCommentTrivia => _multiLineDocumentationCommentTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind None => _none.Value;
        public static NavCodeAnalysis.SyntaxKind NotEqualsExpression => _notEqualsExpression.Value;
        public static NavCodeAnalysis.SyntaxKind NotEqualsToken => _notEqualsToken.Value;
        public static NavCodeAnalysis.SyntaxKind NotKeyword => _notKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ObjectNameReference => _objectId.Value;
        public static NavCodeAnalysis.SyntaxKind ObjectId => _objectId.Value;
        public static NavCodeAnalysis.SyntaxKind ObjectReference => _objectReference.Value;
        public static NavCodeAnalysis.SyntaxKind OpenBraceToken => _openBraceToken.Value;
        public static NavCodeAnalysis.SyntaxKind OpenParenToken => _openParenToken.Value;
        public static NavCodeAnalysis.SyntaxKind OptionAccessExpression => _optionAccessExpression.Value;
        public static NavCodeAnalysis.SyntaxKind OptionDataType => _optionDataType.Value;
        public static NavCodeAnalysis.SyntaxKind PageCustomAction => _pageCustomAction.Value;
        public static NavCodeAnalysis.SyntaxKind PageCustomizationObject => _pageCustomizationObject.Value;
        public static NavCodeAnalysis.SyntaxKind PageExtensionObject => _pageExtensionObject.Value;
        public static NavCodeAnalysis.SyntaxKind PageKeyword => _pageKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind PageLabel => _pageLabel.Value;
        public static NavCodeAnalysis.SyntaxKind PageObject => _pageObject.Value;
        public static NavCodeAnalysis.SyntaxKind PagePart => _pagePart.Value;
        public static NavCodeAnalysis.SyntaxKind PageSystemAction => _pageSystemAction.Value;
        public static NavCodeAnalysis.SyntaxKind PageSystemPart => _pageSystemPart.Value;
        public static NavCodeAnalysis.SyntaxKind PageView => _pageView.Value;
        public static NavCodeAnalysis.SyntaxKind PageAnalysisView => _pageAnalysisView.Value;
        public static NavCodeAnalysis.SyntaxKind PageAnalysisViewList => _pageAnalysisViewList.Value;
        public static NavCodeAnalysis.SyntaxKind PageExtensionAnalysisViewList => _pageExtensionAnalysisViewList.Value;
        public static NavCodeAnalysis.SyntaxKind AnalysisViewAddChange => _analysisViewAddChange.Value;
        public static NavCodeAnalysis.SyntaxKind AnalysisViewModifyChange => _analysisViewModifyChange.Value;
        public static NavCodeAnalysis.SyntaxKind PageActionArea => _pageActionArea.Value;
        public static NavCodeAnalysis.SyntaxKind PageActionGroup => _pageActionGroup.Value;
        public static NavCodeAnalysis.SyntaxKind PageActionSeparator => _pageActionSeparator.Value;
        public static NavCodeAnalysis.SyntaxKind PageArea => _pageArea.Value;
        public static NavCodeAnalysis.SyntaxKind ParenthesizedExpression => _parenthesizedExpression.Value;
        public static NavCodeAnalysis.SyntaxKind Parameter => _parameter.Value;
        public static NavCodeAnalysis.SyntaxKind PermissionPropertyValue => _permissionPropertyValue.Value;
        public static NavCodeAnalysis.SyntaxKind PermissionSet => _permissionSet.Value;
        public static NavCodeAnalysis.SyntaxKind PermissionSetExtension => _permissionSetExtension.Value;
        public static NavCodeAnalysis.SyntaxKind PermissionValue => _permissionValue.Value;
        public static NavCodeAnalysis.SyntaxKind WhiteSpaceTrivia => _whiteSpaceTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind DisableKeyword => _disableKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind PragmaWarningDirectiveTrivia => _pragmaWarningDirectiveTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind RegionDirectiveTrivia => _regionDirectiveTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind EndRegionDirectiveTrivia => _endRegionDirectiveTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind ProfileExtensionObject => _profileExtensionObject.Value;
        public static NavCodeAnalysis.SyntaxKind ProfileObject => _profileObject.Value;
        public static NavCodeAnalysis.SyntaxKind Property => _property.Value;
        public static NavCodeAnalysis.SyntaxKind PropertyName => _propertyName.Value;
        public static NavCodeAnalysis.SyntaxKind QualifiedName => _qualifiedName.Value;
        public static NavCodeAnalysis.SyntaxKind QueryColumn => _queryColumn.Value;
        public static NavCodeAnalysis.SyntaxKind QueryDataItem => _queryDataItem.Value;
        public static NavCodeAnalysis.SyntaxKind QueryFilter => _queryFilter.Value;
        public static NavCodeAnalysis.SyntaxKind QueryObject => _queryObject.Value;
        public static NavCodeAnalysis.SyntaxKind QueryKeyword => _queryKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind RepeatStatement => _repeatStatement.Value;
        public static NavCodeAnalysis.SyntaxKind ReturnValue => _returnValue.Value;
        public static NavCodeAnalysis.SyntaxKind RangeExpression => _rangeExpression.Value;
        public static NavCodeAnalysis.SyntaxKind ReportColumn => _reportColumn.Value;
        public static NavCodeAnalysis.SyntaxKind ReportDataItem => _reportDataItem.Value;
        public static NavCodeAnalysis.SyntaxKind ReportExtensionObject => _reportExtensionObject.Value;
        public static NavCodeAnalysis.SyntaxKind ReportKeyword => _reportKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind ReportLabel => _reportLabel.Value;
        public static NavCodeAnalysis.SyntaxKind ReportLayout => _reportLayout.Value;
        public static NavCodeAnalysis.SyntaxKind ReportObject => _reportObject.Value;
        public static NavCodeAnalysis.SyntaxKind RequestPage => _requestPage.Value;
        public static NavCodeAnalysis.SyntaxKind SemicolonToken => _semicolonToken.Value;
        public static NavCodeAnalysis.SyntaxKind StringLiteralToken => _stringLiteralToken.Value;
        public static NavCodeAnalysis.SyntaxKind StringLiteralValue => _stringLiteralValue.Value;
        public static NavCodeAnalysis.SyntaxKind SingleLineDocumentationCommentTrivia => _singleLineDocumentationCommentTrivia.Value;
        public static NavCodeAnalysis.SyntaxKind SubtypedDataType => _subtypedDataType.Value;
        public static NavCodeAnalysis.SyntaxKind SystemKeyword => _systemKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind TableDataKeyword => _tableDataKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind TableExtensionObject => _tableExtensionObject.Value;
        public static NavCodeAnalysis.SyntaxKind TableKeyword => _tableKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind TableObject => _tableObject.Value;
        public static NavCodeAnalysis.SyntaxKind TextConstDataType => _textConstDataType.Value;
        public static NavCodeAnalysis.SyntaxKind TriggerDeclaration => _triggerDeclaration.Value;
        public static NavCodeAnalysis.SyntaxKind TrueKeyword => _trueKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind UnaryEqualsFilterExpression => _unaryEqualsFilterExpression.Value;
        public static NavCodeAnalysis.SyntaxKind UnaryNotExpression => _unaryNotExpression.Value;
        public static NavCodeAnalysis.SyntaxKind UntilKeyword => _untilKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind VarKeyword => _varKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind VarSection => _varSection.Value;
        public static NavCodeAnalysis.SyntaxKind WhileKeyword => _whileKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind WhileStatement => _whileStatement.Value;
        public static NavCodeAnalysis.SyntaxKind XmlElement => _xmlElement.Value;
        public static NavCodeAnalysis.SyntaxKind XmlPortKeyword => _xmlPortKeyword.Value;
        public static NavCodeAnalysis.SyntaxKind XmlNameAttribute => _xmlNameAttribute.Value;
        public static NavCodeAnalysis.SyntaxKind XmlPortObject => _xmlPortObject.Value;
    }

    #region Helper Methods

    private static Lazy<ImmutableDictionary<string, string>> CreateEnumDictionary<TEnum>()
        where TEnum : struct, Enum
    {
        return new Lazy<ImmutableDictionary<string, string>>(() =>
            Enum.GetNames(typeof(TEnum))
                .ToImmutableDictionary(
                    name => name,
                    name => name,
                    StringComparer.OrdinalIgnoreCase));
    }

    #endregion
}