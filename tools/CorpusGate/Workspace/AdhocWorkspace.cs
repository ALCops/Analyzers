// Adapted from ALCops/RoslynTestKit (Helpers/AdhocWorkspace.cs, Apache License 2.0): the parts this tool needs.
using System.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces.Host;

namespace ALCops.CorpusGate;

/// <summary>
/// An in-memory workspace: projects and documents are added through the API and never persisted.
/// <c>ProjectInfo.Create</c> is called through reflection because its parameter list differs between SDK versions.
/// </summary>
internal sealed class AdhocWorkspace : Workspace
{
    private static readonly Lazy<(MethodInfo Method, ParameterInfo[] Parameters)> ProjectInfoCreate = new(() =>
    {
        var method = typeof(ProjectInfo)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "Create")
            ?? throw new InvalidOperationException("ProjectInfo.Create was not found in Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces");
        return (method, method.GetParameters());
    });

    public AdhocWorkspace()
        : base(HostServices.DefaultHost, "Custom")
    {
    }

    public override bool CanApplyChange(ApplyChangesKind feature) => true;

    /// <summary>Adds a project and returns it; the settings fill the parameters of <c>ProjectInfo.Create</c> that they name.</summary>
    public Project AddProject(string name, string language, ProjectSettings settings)
    {
        var info = CreateProjectInfo(name, language, settings);
        if (settings.ProjectInfoCustomizer is { } customize)
        {
            info = customize(info);
        }

        OnProjectAdded(info);
        return CurrentSolution.GetProject(info.Id) ?? throw new InvalidOperationException($"project '{name}' was not added");
    }

    private static ProjectInfo CreateProjectInfo(string name, string language, ProjectSettings settings)
    {
        var (method, parameters) = ProjectInfoCreate.Value;
        var arguments = parameters.Select(parameter => ArgumentFor(parameter, name, language, settings)).ToArray();
        return method.Invoke(null, arguments) as ProjectInfo
            ?? throw new InvalidOperationException("ProjectInfo.Create did not return a ProjectInfo");
    }

    private static object? ArgumentFor(ParameterInfo parameter, string name, string language, ProjectSettings settings)
        => parameter.Name?.ToUpperInvariant() switch
        {
            "ID" => ProjectId.CreateNewId(),
            "VERSION" => VersionStamp.Create(),
            "NAME" or "ASSEMBLYNAME" => name,
            "LANGUAGE" => language,
            "PACKAGECACHEPATHS" when settings.PackageCachePaths is { } packageCachePaths => packageCachePaths,
            "PARSEOPTIONS" when settings.ParseOptions is { } parseOptions => parseOptions,
            "RULESETPATH" when settings.RuleSetPath is { } ruleSetPath => ruleSetPath,
            _ when parameter.HasDefaultValue => parameter.DefaultValue,
            _ => parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null,
        };
}
