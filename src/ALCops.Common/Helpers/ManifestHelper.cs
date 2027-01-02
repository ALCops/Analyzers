using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine;
using Microsoft.Dynamics.Nav.CodeAnalysis.Packaging;

namespace ALCops.Common.Extensions;

/// <summary>
/// Reads the compilation's <c>app.json</c> with the compiler's own manifest reader.
/// The SDK's ready-made helper is not used: it lives in <c>Microsoft.Dynamics.Nav.Analyzers.Common</c>, which the AL
/// hosts make resolvable only when one of Microsoft's own cops is configured.
/// </summary>
public static class ManifestHelper
{
    /// <summary>
    /// Returns null when the compilation has no file system, or when its <c>app.json</c> is missing or malformed.
    /// </summary>
    public static NavAppManifest? GetManifest(Compilation compilation)
    {
        IFileSystem? fileSystem = compilation.FileSystem;
        if (fileSystem is null || !fileSystem.Exists(ProjectManifest.ProjectManifestFileName))
            return null;

        using var stream = new MemoryStream(fileSystem.ReadBytes(ProjectManifest.ProjectManifestFileName));
        using var reader = new StreamReader(stream, detectEncodingFromByteOrderMarks: true);
        string directoryPath = fileSystem.GetDirectoryPath();
        string manifestPath = Path.Combine(directoryPath, ProjectManifest.ProjectManifestFileName);

        return ProjectManifestHelper.ReadFromStringWithReflection(directoryPath, manifestPath, reader.ReadToEnd())?.AppManifest;
    }
}
