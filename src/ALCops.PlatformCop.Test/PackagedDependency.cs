using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.SymbolReference;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    /// <summary>
    /// Analyzes code whose dependency is an .app package: its objects have symbols but no syntax. RoslynTestKit only
    /// supports dependencies as projects.
    /// </summary>
    internal static class PackagedDependency
    {
        public static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(DiagnosticAnalyzer analyzer, string dependencyCode, string code)
        {
            var dependency = Compilation.Create(
                "DependencyApp",
                publisher: "Default Publisher",
                version: new Version(1, 0, 0, 0),
                appId: Guid.NewGuid(),
                syntaxTrees: [SyntaxTree.ParseObjectText(dependencyCode)],
                options: new CompilationOptions());
            AssertNoErrors(dependency);
            var dependencyModule = dependency.GetDeclaredApplicationObjectSymbols().First().ContainingModule!;

            var compilation = Compilation.Create(
                    "TestApp",
                    publisher: "Default Publisher",
                    version: new Version(1, 0, 0, 0),
                    appId: Guid.NewGuid(),
                    syntaxTrees: [SyntaxTree.ParseObjectText(code)],
                    options: new CompilationOptions())
                .WithReferenceLoader(new PackagedSymbolsLoader(dependencyModule))
                .WithReferences([new SymbolReferenceSpecification(dependencyModule.Publisher, dependencyModule.Name, dependencyModule.Version, appId: dependencyModule.AppId)]);
            AssertNoErrors(compilation);

            return await compilation
                .WithAnalyzers([analyzer], options: null, cancellationToken: CancellationToken.None)
                .GetAnalyzerDiagnosticsAsync()
                .ConfigureAwait(false);
        }

        private static void AssertNoErrors(Compilation compilation) =>
            Assert.That(
                compilation.GetDiagnostics(CancellationToken.None).Where(d => d.Severity == DiagnosticSeverity.Error),
                Is.Empty);

        /// <summary>
        /// Serves the symbol reference the compiler would write into the .app package of a module.
        /// </summary>
        private sealed class PackagedSymbolsLoader : ISymbolReferenceLoader
        {
            private readonly ModuleDefinition _module;

            public PackagedSymbolsLoader(IModuleSymbol module)
            {
                using var stream = new MemoryStream();
                CompilationUtilities.WriteSymbolReference(stream, module);
                using var symbols = new MemoryStream(stream.ToArray());
                _module = SymbolReferenceJsonReader.ReadModule(symbols);
            }

            public ModuleDefinition LoadModule(SymbolReferenceSpecification reference, IList<Diagnostic> diagnostics) => _module;

            public IEnumerable<SymbolReferenceSpecification> GetDependencies(SymbolReferenceSpecification reference, IList<Diagnostic> diagnostics) => [];

            public ModuleInfo LoadModuleInfo(SymbolReferenceSpecification reference, IList<Diagnostic> diagnostics, LoadModuleInfoFlags loadOptions = LoadModuleInfoFlags.Symbols) =>
                new(_module);
        }
    }
}
