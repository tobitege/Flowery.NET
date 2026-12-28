using System.Reflection;
using Avalonia;
using Xunit;

namespace Flowery.NET.Photos.Tests;

public sealed class ReleaseNotesTests
{
    [Fact]
    public void TheLatestAvaloniaUpgradeNoteMatchesTheVersionLoadedByPhotos()
    {
        var version = typeof(AvaloniaObject).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
        var changelog = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "CHANGELOG.md");
        var dependency = File.ReadLines(changelog)
            .FirstOrDefault(line => line.StartsWith("- Updated all Avalonia packages", StringComparison.Ordinal));
        Assert.NotNull(dependency);
        Assert.StartsWith($"- Updated all Avalonia packages to {version} ", dependency);
    }
}
