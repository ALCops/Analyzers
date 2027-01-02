using System.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.Common.Reflection;

/// <summary>
/// COMPAT(netstandard2.1, net8.0): Reflection-based access to the <see cref="ProjectManifest"/> overload that applies
/// <c>Directory.App.Props.json</c>, a file in the app folder or a parent folder with variables and default values for
/// <c>app.json</c>. Its <c>ProjectManifestProps</c> type is absent from the 12.0 and the first 16.0 SDK, which the
/// netstandard2.1 and net8.0 binaries are compiled against; an SDK without the type ignores the file.
/// </summary>
public static class ProjectManifestHelper
{
    private static readonly Type? _propsType =
        typeof(ProjectManifest).Assembly.GetType("Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine.ProjectManifestProps");

    private static readonly Lazy<MethodInfo?> _loadPropsFromFile = new(
        () => _propsType?.GetMethod("LoadFromFile", new[] { typeof(string), typeof(IList<Diagnostic>) }),
        LazyThreadSafetyMode.PublicationOnly);

    private static readonly Lazy<MethodInfo?> _readFromStringWithProps = new(
        () => _propsType is null
            ? null
            : typeof(ProjectManifest).GetMethod(
                nameof(ProjectManifest.ReadFromString),
                new[] { typeof(string), typeof(string), _propsType, typeof(IList<Diagnostic>) }),
        LazyThreadSafetyMode.PublicationOnly);

    public static ProjectManifest? ReadFromStringWithReflection(string directoryPath, string manifestPath, string manifestString)
    {
        MethodInfo? loadPropsFromFile = _loadPropsFromFile.Value;
        MethodInfo? readFromStringWithProps = _readFromStringWithProps.Value;
        if (loadPropsFromFile is null || readFromStringWithProps is null)
            return ProjectManifest.ReadFromString(manifestPath, manifestString, new List<Diagnostic>());

        object? props = Invoke(loadPropsFromFile, directoryPath, new List<Diagnostic>());
        return (ProjectManifest?)Invoke(readFromStringWithProps, manifestPath, manifestString, props, new List<Diagnostic>());
    }

    private static object? Invoke(MethodInfo method, params object?[] arguments) =>
        method.Invoke(obj: null, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);
}
