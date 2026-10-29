using Bunit;
using Microsoft.AspNetCore.Components;
using Osirion.Blazor.Components;
using Osirion.Blazor.Core.Models;
using Osirion.Blazor.Core.Tests.Base;
using Shouldly;

namespace Osirion.Blazor.Core.Tests.Components.Sections;

/// <summary>
/// The parameters a marketing look builds on: the hero's pill eyebrow, chips, preview and offset image, the card badge,
/// the steps as cards, the accent band and the section icon. Tests named <c>_Guard</c> hold that a component without the
/// new parameter keeps its markup.
/// </summary>
public class MarketingLookTests : OsirionComponentTestBase
{
    public MarketingLookTests() => SetRendererInfo(new RendererInfo("Static", false));

    [Fact]
    public void HeroSection_EyebrowPill_AddsTheClassAndADecorativeDot()
    {
        var cut = RenderStatic<HeroSection>(p => p.Add(c => c.Title, "T").Add(c => c.Eyebrow, "Platform").Add(c => c.EyebrowPill, true));

        var eyebrow = cut.Find("p.osirion-hero-eyebrow");
        eyebrow.ClassList.ShouldContain("osirion-hero-eyebrow-pill");
        eyebrow.QuerySelector("span.osirion-hero-eyebrow-dot")!.GetAttribute("aria-hidden").ShouldBe("true");
        eyebrow.TextContent.ShouldBe("Platform");
    }

    [Fact]
    public void HeroSection_EyebrowWithoutPill_IsOnlyItsText_Guard()
    {
        var cut = RenderStatic<HeroSection>(p => p.Add(c => c.Title, "T").Add(c => c.Eyebrow, "Platform"));

        var eyebrow = cut.Find("p.osirion-hero-eyebrow");
        eyebrow.ClassName.ShouldBe("osirion-hero-eyebrow");
        eyebrow.ChildNodes.ShouldHaveSingleItem().TextContent.ShouldBe("Platform");
    }

    [Fact]
    public void HeroSection_Chips_RenderAListWithoutEmptyPhrases()
    {
        var cut = RenderStatic<HeroSection>(p => p.Add(c => c.Title, "T").Add(c => c.Chips, ["One", " ", "Two"]));

        cut.FindAll("ul.osirion-hero-chips > li.osirion-hero-chip").Select(chip => chip.TextContent).ShouldBe(["One", "Two"]);
    }

    [Fact]
    public void HeroSection_Preview_RendersUnderTheGridInAWindow()
    {
        RenderFragment preview = builder => builder.AddMarkupContent(0, "<img src=\"/shot.webp\" alt=\"Shot\">");
        var cut = RenderStatic<HeroSection>(p => p.Add(c => c.Title, "T").Add(c => c.Preview, preview));

        cut.Find("section").ClassList.ShouldContain("osirion-hero-with-preview");
        var window = cut.Find(".osirion-hero-container > .osirion-hero-preview");
        window.QuerySelector(".osirion-hero-image-frame-bar")!.GetAttribute("aria-hidden").ShouldBe("true");
        window.QuerySelector("img")!.GetAttribute("src").ShouldBe("/shot.webp");
    }

    [Fact]
    public void HeroSection_OffsetImage_AddsTheOffsetClass_AndFrameImageWins()
    {
        var offset = RenderStatic<HeroSection>(p => p.Add(c => c.ImageUrl, "/a.png").Add(c => c.OffsetImage, true));
        var both = RenderStatic<HeroSection>(p => p.Add(c => c.ImageUrl, "/a.png").Add(c => c.OffsetImage, true).Add(c => c.FrameImage, true));

        offset.Find(".osirion-hero-image-container").ClassList.ShouldContain("osirion-hero-image-offset");
        both.Find(".osirion-hero-image-container").ClassList.ShouldContain("osirion-hero-image-framed");
        both.Find(".osirion-hero-image-container").ClassList.ShouldNotContain("osirion-hero-image-offset");
    }

    [Fact]
    public void OsirionFeatureCard_Badge_RendersAPillBeforeTheTitle()
    {
        var cut = Render<OsirionFeatureCard>(p => p.Add(c => c.Title, "Pay what was worked").Add(c => c.Badge, "CFO"));

        var content = cut.Find(".osirion-feature-card-content");
        content.Children[0].ClassName.ShouldBe("osirion-feature-card-badge");
        content.Children[0].TextContent.ShouldBe("CFO");
        content.Children[1].ClassName.ShouldBe("osirion-feature-card-title");
    }

    [Fact]
    public void OsirionFeatureCard_WithoutBadge_HasNone_Guard()
    {
        var cut = Render<OsirionFeatureCard>(p => p.Add(c => c.Title, "Card"));

        cut.FindAll(".osirion-feature-card-badge").ShouldBeEmpty();
    }

    [Fact]
    public void OsirionSteps_Cards_AddTheCardsClass_AndWinOverVertical()
    {
        var cut = Render<OsirionSteps>(p => p
            .Add(s => s.Items, [new StepItem("One")])
            .Add(s => s.Vertical, true)
            .Add(s => s.Appearance, StepsAppearance.Cards));

        cut.Find("ol").ClassName.ShouldBe("osirion-steps osirion-steps-cards");
    }

    [Fact]
    public void OsirionCallToActionSection_AccentAndTitleContent_BrandTheBand()
    {
        RenderFragment title = builder =>
        {
            builder.AddContent(0, "See it on ");
            builder.OpenElement(1, "span");
            builder.AddContent(2, "your shifts");
            builder.CloseElement();
        };
        var cut = Render<OsirionCallToActionSection>(p => p
            .Add(c => c.Title, "See it on your shifts")
            .Add(c => c.TitleContent, title)
            .Add(c => c.Variant, SectionVariant.Accent));

        var section = cut.Find("section");
        section.ClassList.ShouldContain("osirion-call-to-action-accent");
        BandTheme(section).ShouldBe("dark");
        var heading = cut.Find("h2.osirion-call-to-action-title");
        heading.TextContent.ShouldBe("See it on your shifts");
        section.GetAttribute("aria-labelledby").ShouldBe(heading.Id);
    }

    [Fact]
    public void OsirionCallToActionSection_WithoutVariant_KeepsItsClassAndNoTheme_Guard()
    {
        var cut = Render<OsirionCallToActionSection>(p => p.Add(c => c.Title, "Book"));

        var section = cut.Find("section");
        section.ClassName.ShouldBe("osirion-call-to-action-section");
        BandTheme(section).ShouldBeNull();
        cut.Find("h2").TextContent.ShouldBe("Book");
    }

    [Fact]
    public void OsirionBaseSection_Accent_AddsTheClassAndTheDarkTheme()
    {
        var cut = Render<OsirionBaseSection>(p => p.Add(c => c.Title, "T").Add(c => c.Variant, SectionVariant.Accent));

        var section = cut.Find("section");
        section.ClassList.ShouldContain("osirion-section-variant-accent");
        BandTheme(section).ShouldBe("dark");
    }

    [Theory]
    [InlineData(SectionVariant.Tinted, "osirion-section-variant-tinted")]
    [InlineData(SectionVariant.Dark, "osirion-section-variant-dark")]
    public void OsirionBaseSection_ExistingVariants_KeepTheirClass_Guard(SectionVariant variant, string expected)
    {
        var cut = Render<OsirionBaseSection>(p => p.Add(c => c.Title, "T").Add(c => c.Variant, variant));

        cut.Find("section").ClassList.ShouldContain(expected);
    }

    [Fact]
    public void OsirionBaseSection_Icon_IsADecorativeTileBeforeTheEyebrow()
    {
        RenderFragment icon = builder => builder.AddMarkupContent(0, "<svg></svg>");
        var cut = Render<OsirionBaseSection>(p => p.Add(c => c.Title, "T").Add(c => c.Eyebrow, "E").Add(c => c.Icon, icon));

        var header = cut.Find(".osirion-section-header");
        header.Children[0].ClassName.ShouldBe("osirion-section-icon");
        header.Children[0].GetAttribute("aria-hidden").ShouldBe("true");
        header.Children[1].ClassName.ShouldBe("osirion-section-eyebrow");
    }

    // The band writes the attribute the configured framework reads: data-bs-theme under Bootstrap, data-theme otherwise.
    private static string? BandTheme(AngleSharp.Dom.IElement section) =>
        section.GetAttribute("data-bs-theme") ?? section.GetAttribute("data-theme");
}
