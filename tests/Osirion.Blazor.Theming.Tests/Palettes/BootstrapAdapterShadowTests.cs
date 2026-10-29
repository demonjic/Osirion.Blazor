using System.Text.RegularExpressions;
using Shouldly;

namespace Osirion.Blazor.Theming.Tests.Palettes;

/// <summary>The shadow tokens the Bootstrap adapter derives.</summary>
public partial class BootstrapAdapterShadowTests
{
    // Fails before the fix: --osirion-shadow-xl and -2xl were calc() of a shadow list, which is not a value, so every
    // box-shadow that used either token was dropped by the browser and the element had no shadow at all.
    [Theory]
    [InlineData("bootstrap-adapter.css")]
    [InlineData("bootstrap-adapter.min.css")]
    public void ShadowTokens_AreShadowLists_NotCalculations(string file)
    {
        // Arrange
        var css = File.ReadAllText(RepositoryFiles.ThemingCss("adapters/" + file));

        // Act
        var values = ShadowToken().Matches(css).Select(match => match.Groups["value"].Value).ToList();

        // Assert
        values.ShouldNotBeEmpty();
        values.ShouldAllBe(value => !value.Contains("calc(", StringComparison.Ordinal));
    }

    [GeneratedRegex(@"--osirion-shadow-[a-z0-9]+\s*:\s*(?<value>[^;]+);")]
    private static partial Regex ShadowToken();
}
