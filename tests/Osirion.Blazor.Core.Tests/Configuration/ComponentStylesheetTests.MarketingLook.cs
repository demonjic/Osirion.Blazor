using Shouldly;

namespace Osirion.Blazor.Core.Tests.Configuration;

/// <summary>Stylesheet rules of the marketing look that no rendered markup shows.</summary>
public partial class ComponentStylesheetTests
{
    // Fails before the fix: a card without an image kept the fixed content height of its size (450px for the default
    // size) and centred its text in it, so a short card showed a tall empty area above the title.
    [Fact]
    public void FeatureCard_WithoutAnImage_IsAsTallAsItsContent()
    {
        // Act
        var css = Squash(ComponentCss("Cards", "OsirionFeatureCard.razor.css"));

        // Assert
        css.ShouldContain(
            ".osirion-feature-card.osirion-feature-card-with-icon.osirion-feature-card-content,.osirion-feature-card.osirion-feature-card-without-image.osirion-feature-card-content{min-height:0;height:auto;}");
    }

    // Fails before the fix: the stretched read more link sits over the foot of the content; without a free line the
    // last listed item was covered by it.
    [Fact]
    public void FeatureCard_StretchedReadMoreLink_KeepsALineFree()
    {
        // Act
        var css = Squash(ComponentCss("Cards", "OsirionFeatureCard.razor.css"));

        // Assert
        css.ShouldContain(".osirion-feature-card-content:has(>.osirion-read-more-stretched)::after{");
    }

    // Titles written through TitleContent are rendered by the parent, outside the section's scope; the heading look
    // reaches them through ::deep.
    [Fact]
    public void SectionAndHero_TitleContent_GetTheHeadingLook()
    {
        // Act
        var section = Squash(ComponentCss("Sections", "OsirionBaseSection.razor.css"));
        var hero = Squash(ComponentCss("Sections", "HeroSection.razor.css"));

        // Assert
        section.ShouldContain(".osirion-section-header::deep.osirion-section-title{");
        hero.ShouldContain(".osirion-hero-content::deep.osirion-hero-title{");
    }

    // A guard: every new visual token falls back to the value the rule used before it, so a site that sets none of them
    // looks the same.
    [Theory]
    [InlineData("Sections", "OsirionBaseSection.razor.css", "text-transform:var(--osirion-eyebrow-text-transform,uppercase);")]
    [InlineData("Sections", "OsirionBaseSection.razor.css", "letter-spacing:var(--osirion-eyebrow-letter-spacing,0.08em);")]
    [InlineData("Sections", "OsirionBaseSection.razor.css", "background:var(--osirion-section-tinted-background,var(--osirion-background-secondary,#f9fafb));")]
    [InlineData("Sections", "OsirionBaseSection.razor.css", "padding:var(--osirion-section-padding-medium,var(--osirion-spacing-12,3rem))0;")]
    [InlineData("Cards", "OsirionFeatureCard.razor.css", "padding:var(--osirion-feature-card-padding,var(--osirion-spacing-4,1rem));")]
    [InlineData("Cards", "OsirionFeatureCard.razor.css", "font-size:var(--osirion-card-title-font-size,clamp(1.5rem,3.5vw,2.5rem));")]
    public void NewTokens_FallBackToThePreviousValues_Guard(string folder, string file, string rule)
    {
        Squash(ComponentCss(folder, file)).ShouldContain(rule);
    }
}
