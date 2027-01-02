using System.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.Test.Conventions;

/// <summary>
/// Source-linked into every cop test project to check the titles shown in rule listings.
/// </summary>
public sealed class DiagnosticTitles
{
    /// <summary>
    /// A title is shown without arguments, so a placeholder stays visible. A message format without a
    /// placeholder used as the title is only found by comparing the two.
    /// </summary>
    [Test]
    public void EveryDiagnosticTitleIsNotTheMessageFormat()
    {
        var testAssemblyName = Assembly.GetExecutingAssembly().GetName().Name!;
        var copAssemblyName = testAssemblyName[..^".Test".Length];
        var copAssembly = Assembly.Load(copAssemblyName);
        var descriptorType = copAssembly.GetType($"{copAssemblyName}.DiagnosticDescriptors", throwOnError: true)!;
        var descriptors = descriptorType.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(DiagnosticDescriptor))
            .Select(field => (DiagnosticDescriptor)field.GetValue(null)!)
            .ToArray();

        Assert.That(descriptors, Is.Not.Empty);

        Assert.Multiple(() =>
        {
            foreach (var descriptor in descriptors)
            {
                var title = descriptor.Title.ToString();
                Assert.That(title, Is.Not.Empty, $"{copAssemblyName}: {descriptor.Id}");
                Assert.That(title, Does.Not.Contain("{"), $"{copAssemblyName}: {descriptor.Id}");
                Assert.That(title, Is.Not.EqualTo(descriptor.MessageFormat.ToString()), $"{copAssemblyName}: {descriptor.Id}");
            }
        });
    }
}
