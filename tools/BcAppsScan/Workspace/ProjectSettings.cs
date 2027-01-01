// Adapted from ALCops/RoslynTestKit (Helpers/ProjectSettings.cs, Apache License 2.0), where the type is internal.
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.BcAppsScan;

/// <summary>
/// Project-level settings handed to <see cref="AdhocWorkspace.AddProject(string, string, ProjectSettings)"/>.
/// </summary>
internal sealed class ProjectSettings
{
    public string? RuleSetPath { get; set; }

    public List<string>? PackageCachePaths { get; set; }

    public ParseOptions? ParseOptions { get; set; }

    public Func<ProjectInfo, ProjectInfo>? ProjectInfoCustomizer { get; set; }
}
