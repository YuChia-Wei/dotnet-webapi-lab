using System;
using System.Linq;
using System.Reflection;
using Xunit;

namespace dotnetLab.Tests.Architecture;

/// <summary>Checks the direct assembly dependency selected by this test.</summary>
public sealed class ApplicationMustNotReferenceSampleDb
{
    /// <summary>Verifies that the source assembly has no direct reference to the forbidden assembly.</summary>
    [Fact]
    public void Source_must_not_reference_the_forbidden_assembly()
    {
        var source = typeof(global::dotnetLab.Application.SimpleDocument.Commands.UpdateSimpleDocumentDescriptionCommandHandler).Assembly;
        var forbidden = typeof(global::dotnetLab.Persistence.Metadata.SampleDb.SampleDbContext).Assembly.GetName();
        Assert.False(MatchesTarget(source.GetName()), "Select types from two distinct assemblies.");

        var edge = source.GetReferencedAssemblies().FirstOrDefault(MatchesTarget);
        Assert.True(edge is null,
            $"{nameof(ApplicationMustNotReferenceSampleDb)}: {source.FullName} -> {edge?.FullName}. " +
            $"Remove the forbidden direct reference from {source.Location}.");

        bool MatchesTarget(AssemblyName reference) =>
            string.Equals(reference.Name, forbidden.Name, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(reference.CultureName, forbidden.CultureName, StringComparison.OrdinalIgnoreCase) &&
            (reference.GetPublicKeyToken() ?? Array.Empty<byte>())
                .SequenceEqual(forbidden.GetPublicKeyToken() ?? Array.Empty<byte>());
    }
}