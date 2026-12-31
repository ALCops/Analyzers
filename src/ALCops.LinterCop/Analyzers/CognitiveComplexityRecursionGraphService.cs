using System.Collections.Concurrent;
using System.Collections.Immutable;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.LinterCop.Analyzers;

/// <summary>
/// The call graph of the compilation, keyed on the declaration syntax of each procedure.
/// </summary>
/// <remarks>
/// <see cref="IMethodSymbol.Id"/> cannot identify a procedure: it hashes the name, return type and parameters but
/// not the containing object, so procedures with the same signature on two objects share it. The declaration node is
/// unique, leads straight to the body, and stays the same when callers resolve symbols through another semantic model.
/// </remarks>
internal sealed class CognitiveComplexityRecursionGraphService
{
    private readonly Compilation _compilation;
    private readonly ConcurrentDictionary<SyntaxTree, SemanticModel> _semanticModels = new();
    private readonly ConcurrentDictionary<MethodDeclarationSyntax, Lazy<ImmutableArray<MethodDeclarationSyntax>>> _invokedMethods = new();

    public CognitiveComplexityRecursionGraphService(Compilation compilation)
    {
        _compilation = compilation ?? throw new ArgumentNullException(nameof(compilation));
    }

    /// <summary>
    /// Returns the declaration of a procedure, or <see langword="null"/> when it has none (built-in methods,
    /// procedures of a symbol package).
    /// </summary>
    public static MethodDeclarationSyntax? GetDeclaration(IMethodSymbol method)
        => method.DeclaringSyntaxReference?.GetSyntax() as MethodDeclarationSyntax;

    public ImmutableArray<MethodDeclarationSyntax> GetInvokedMethods(MethodDeclarationSyntax method)
    {
        var lazy = _invokedMethods.GetOrAdd(
            method,
            declaration => new Lazy<ImmutableArray<MethodDeclarationSyntax>>(
                () => BuildInvokedMethods(declaration),
                LazyThreadSafetyMode.ExecutionAndPublication));

        return lazy.Value;
    }

    private SemanticModel GetCachedSemanticModel(SyntaxTree tree)
        => _semanticModels.GetOrAdd(tree, t => _compilation.GetSemanticModel(t));

    private ImmutableArray<MethodDeclarationSyntax> BuildInvokedMethods(MethodDeclarationSyntax method)
    {
        var body = method.Body;
        if (body is null || body.Statements.Count == 0)
            return ImmutableArray<MethodDeclarationSyntax>.Empty;

        // The syntax tree of a procedure in a project-referenced app belongs to that app's compilation;
        // GetSemanticModel throws for it. Such an app cannot call back into this one.
        if (!_compilation.ContainsSyntaxTree(method.SyntaxTree))
            return ImmutableArray<MethodDeclarationSyntax>.Empty;

        var semanticModel = GetCachedSemanticModel(method.SyntaxTree);

        var builder = ImmutableArray.CreateBuilder<MethodDeclarationSyntax>();

        foreach (var node in body.DescendantNodes())
        {
            SyntaxNode? target = null;

            if (node is InvocationExpressionSyntax)
                target = node;
            else if (node is MemberAccessExpressionSyntax && node.Parent is not InvocationExpressionSyntax)
                target = node;
            else if (node is IdentifierNameSyntax && node.Parent is not InvocationExpressionSyntax && !(node.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == node))
                target = node;

            if (target is null)
                continue;

            // A property-style setter call (`Proc := Value`) leaves the target unresolved; the binder
            // makes the whole assignment statement the invocation.
            var symbol = semanticModel.GetSymbolInfo(target).Symbol;
            var invokedSymbol = symbol is null
                ? semanticModel.GetMethodInvokedByAssignmentSyntax(target)
                : symbol as IMethodSymbol;
            if (invokedSymbol is not null && GetDeclaration(invokedSymbol) is { } declaration)
            {
                builder.Add(declaration);
            }
        }

        return builder.ToImmutable();
    }
}
