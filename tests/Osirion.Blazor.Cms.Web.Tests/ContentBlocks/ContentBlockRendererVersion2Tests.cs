using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Osirion.Blazor.Cms.Web.DependencyInjection;
using Shouldly;

namespace Osirion.Blazor.Cms.Web.Tests.ContentBlocks;

/// <summary>
/// The markup of the second version of the content blocks. Tests named <c>_Guard</c> hold that a block written without
/// a new key renders the markup it rendered before.
/// </summary>
public class ContentBlockRendererVersion2Tests : ContentBlockTestBase
{
    private static readonly RenderFragment Shield = builder => builder.AddMarkupContent(0, "<svg class=\"test-shield\"></svg>");

    private void UseShieldIcon() => Services.AddOsirionContentBlocks(blocks => blocks.AddIcon("shield", Shield));

    [Fact]
    public void Title_HighlightedPhrase_IsASpanAndTheHeadingReadsAsTheSentence()
    {
        var cut = RenderBlocks("""
            blocks:
              - type: section
                title: "Your systems stay. *Hexavera connects them.*"
            """);

        var heading = cut.Find("h2.osirion-section-title");
        heading.TextContent.ShouldBe("Your systems stay. Hexavera connects them.");
        heading.QuerySelector("span.osirion-title-highlight")!.TextContent.ShouldBe("Hexavera connects them.");
    }

    [Fact]
    public void Title_OtherMarkdown_IsShownAsText()
    {
        var cut = RenderBlocks("blocks:\n  - type: section\n    title: \"Plain **bold** and `code` with *one*\"\n");

        var heading = cut.Find("h2.osirion-section-title");
        heading.TextContent.ShouldBe("Plain bold and code with one");
        heading.QuerySelectorAll("strong, code, em").Length.ShouldBe(0);
        heading.QuerySelectorAll("span.osirion-title-highlight").Length.ShouldBe(1);
    }

    [Fact]
    public void Title_WithoutHighlight_HasNoSpan_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - type: section\n    title: \"Plain title\"\n");

        cut.Find("h2.osirion-section-title").InnerHtml.ShouldBe("Plain title");
    }

    [Fact]
    public void Hero_Centered_CentresTheCopyWithAPillEyebrowAndAPreviewWindow()
    {
        var cut = RenderBlocks("""
            blocks:
              - type: hero
                layout: centered
                eyebrow: "Workforce platform"
                title: "Built for *industrial operations*"
                chips: ["Cloud or on premises"]
                preview: { type: image, src: /images/product/dashboard.webp, alt: "The dashboard" }
            """);

        var hero = cut.Find("section.osirion-hero-section");
        hero.ClassList.ShouldContain("osirion-hero-align-center");
        hero.ClassList.ShouldContain("osirion-hero-with-preview");
        cut.Find("p.osirion-hero-eyebrow.osirion-hero-eyebrow-pill span.osirion-hero-eyebrow-dot").ShouldNotBeNull();
        cut.Find("h1.osirion-hero-title span.osirion-title-highlight").TextContent.ShouldBe("industrial operations");
        cut.Find("ul.osirion-hero-chips li.osirion-hero-chip").TextContent.ShouldBe("Cloud or on premises");
        cut.Find(".osirion-hero-preview .osirion-hero-image-frame-bar").GetAttribute("aria-hidden").ShouldBe("true");
        cut.Find(".osirion-hero-preview img").GetAttribute("src").ShouldBe("/images/product/dashboard.webp");
    }

    [Fact]
    public void Hero_WithoutTheNewKeys_KeepsItsMarkup_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - type: hero\n    eyebrow: \"Label\"\n    title: \"Plain\"\n");

        var hero = cut.Find("section.osirion-hero-section");
        hero.ClassList.ShouldContain("osirion-hero-align-left");
        hero.ClassList.ShouldNotContain("osirion-hero-with-preview");
        cut.Find("p.osirion-hero-eyebrow").OuterHtml.ShouldNotContain("pill");
        cut.Find("p.osirion-hero-eyebrow").TextContent.ShouldBe("Label");
        cut.FindAll(".osirion-hero-chips, .osirion-hero-preview").Count.ShouldBe(0);
    }

    [Theory]
    [InlineData("", "osirion-hero-image-offset")]
    [InlineData("frame: offset", "osirion-hero-image-offset")]
    [InlineData("frame: window", "osirion-hero-image-framed")]
    public void Hero_ImageAside_TakesItsFrame(string frame, string expected)
    {
        var cut = RenderBlocks($"""
            blocks:
              - type: hero
                title: "Access"
                aside:
                  type: image
                  src: /images/product/access-doors.webp
                  alt: "Doors"
                  {frame}
            """);

        cut.Find(".osirion-hero-image-container").ClassList.ShouldContain(expected);
    }

    [Fact]
    public void Hero_ImageKey_KeepsItsPlainFrame_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - { type: hero, title: T, image: { src: /a.png, alt: A } }\n");

        cut.Find(".osirion-hero-image-container").ClassName.ShouldBe("osirion-hero-image-container");
    }

    [Fact]
    public void Cards_Badge_ShowsAPillAboveTheTitle()
    {
        var cut = RenderBlocks("blocks:\n  - type: cards\n    items: [{ title: \"Pay what was worked\", badge: \"CFO\" }]\n");

        cut.Find(".osirion-feature-card-badge").TextContent.ShouldBe("CFO");
    }

    [Fact]
    public void Cards_Pillars_RenderCompactItemsWithoutCards()
    {
        UseShieldIcon();
        var cut = RenderBlocks("""
            blocks:
              - type: cards
                style: pillars
                variant: dark
                title: "Built for how plants *really run*"
                items:
                  - { title: "Know who is on site", description: "Every passage.", icon: shield }
                  - { title: "Your systems stay" }
            """);

        cut.FindAll(".osirion-feature-card").Count.ShouldBe(0);
        cut.FindAll("ul.osirion-pillars > li.osirion-pillar").Count.ShouldBe(2);
        cut.Find(".osirion-pillar-icon svg.test-shield").ShouldNotBeNull();
        cut.Find(".osirion-pillar-icon").GetAttribute("aria-hidden").ShouldBe("true");
        cut.Find(".osirion-pillar-description").TextContent.ShouldBe("Every passage.");
        cut.Find("section").ClassList.ShouldContain("osirion-section-variant-dark");
    }

    [Fact]
    public void Cards_ContentStartsAtTheTop()
    {
        var cut = RenderBlocks("blocks:\n  - type: cards\n    items: [{ title: \"Card\" }]\n");

        cut.Find(".osirion-feature-card").ClassList.ShouldContain("osirion-feature-card-content-top-left");
    }

    [Fact]
    public void Steps_Cards_AddTheCardsAppearance()
    {
        var cut = RenderBlocks("blocks:\n  - type: steps\n    style: cards\n    items: [{ title: \"Define\" }, { title: \"Connect\" }]\n");

        cut.Find("ol.osirion-steps").ClassList.ShouldContain("osirion-steps-cards");
    }

    [Fact]
    public void Steps_WithoutStyle_KeepTheList_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - type: steps\n    items: [{ title: \"Define\" }]\n");

        cut.Find("ol.osirion-steps").ClassName.ShouldBe("osirion-steps");
    }

    [Fact]
    public void Cta_Accent_HonoursTheVariantAndTheHighlight()
    {
        var cut = RenderBlocks("""
            blocks:
              - type: cta
                variant: accent
                title: "See Hexavera on *your own shifts*"
                primary_action: { text: "Book a demo", url: /contact }
            """);

        var section = cut.Find("section.osirion-call-to-action-section");
        section.ClassList.ShouldContain("osirion-call-to-action-accent");
        cut.Find(".osirion-call-to-action-title").TextContent.ShouldBe("See Hexavera on your own shifts");
        cut.Find(".osirion-call-to-action-title span.osirion-title-highlight").TextContent.ShouldBe("your own shifts");
    }

    [Fact]
    public void Cta_WithoutVariant_KeepsThePanel_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - type: cta\n    title: \"Book\"\n");

        cut.Find("section").ClassName.ShouldBe("osirion-call-to-action-section");
        cut.Find("section").HasAttribute("data-bs-theme").ShouldBeFalse();
        cut.Find("section").HasAttribute("data-theme").ShouldBeFalse();
    }

    [Fact]
    public void Chips_Marquee_WritesTheListTwiceAndHidesTheCopy()
    {
        var cut = RenderBlocks("""
            blocks:
              - type: chips
                title: "Your systems stay"
                marquee: true
                items: ["SAP SuccessFactors", "Hikvision"]
            """);

        cut.Find(".osirion-chips").ClassList.ShouldContain("osirion-chips-marquee");
        var lists = cut.FindAll(".osirion-chips-track > ul.osirion-chips-list");
        lists.Count.ShouldBe(2);
        lists[0].HasAttribute("aria-hidden").ShouldBeFalse();
        lists[1].GetAttribute("aria-hidden").ShouldBe("true");
        lists[0].QuerySelectorAll("li.osirion-chip").Select(chip => chip.TextContent).ShouldBe(["SAP SuccessFactors", "Hikvision"]);
    }

    [Fact]
    public void Chips_Still_WritesTheListOnce()
    {
        var cut = RenderBlocks("blocks:\n  - type: chips\n    items: [\"ERP\"]\n");

        cut.FindAll("ul.osirion-chips-list").Count.ShouldBe(1);
        cut.FindAll(".osirion-chips-track").Count.ShouldBe(0);
    }

    [Fact]
    public void Checks_RenderAGridWithTheColumnCount()
    {
        var cut = RenderBlocks("""
            blocks:
              - type: checks
                title: "Built for plants that *never stop*"
                columns: 4
                items: ["Food and beverage", "Manufacturing"]
            """);

        var list = cut.Find("ul.osirion-checks");
        list.ClassList.ShouldContain("osirion-checks-columns-4");
        list.QuerySelectorAll("li.osirion-check").Length.ShouldBe(2);
        cut.Find("section").ClassList.ShouldContain("osirion-content-block-checks");
    }

    [Theory]
    [InlineData("window", "osirion-content-block-image-window", 1)]
    [InlineData("offset", "osirion-content-block-image-offset", 0)]
    public void Image_Frame_AddsItsClass(string frame, string expected, int bars)
    {
        var cut = RenderBlocks($"blocks:\n  - {{ type: image, src: /a.webp, alt: A, frame: {frame} }}\n");

        cut.Find("figure").ClassList.ShouldContain(expected);
        cut.FindAll(".osirion-content-block-image-bar").Count.ShouldBe(bars);
    }

    [Fact]
    public void Image_WithoutFrame_KeepsItsMarkup_Guard()
    {
        var cut = RenderBlocks("blocks:\n  - { type: image, src: /a.webp, alt: A }\n");

        cut.Find("figure").ClassName.ShouldBe("osirion-content-block osirion-content-block-image");
        cut.FindAll(".osirion-content-block-image-bar").Count.ShouldBe(0);
    }

    [Fact]
    public void Split_PutsTheHeadingAndIconInTheCopyColumn()
    {
        UseShieldIcon();
        var cut = RenderBlocks("""
            blocks:
              - type: split
                icon: shield
                eyebrow: "Hexavera Access"
                title: "Every door *under control*"
                markdown: "Copy."
                aside: { type: image, src: /a.webp, alt: A }
            """);

        var header = cut.Find(".osirion-split-section-content .osirion-content-block-header");
        header.QuerySelector(".osirion-section-icon svg.test-shield").ShouldNotBeNull();
        header.QuerySelector(".osirion-section-eyebrow")!.TextContent.ShouldBe("Hexavera Access");
        header.QuerySelector("h2.osirion-section-title span.osirion-title-highlight")!.TextContent.ShouldBe("under control");
        cut.FindAll(".osirion-section-header").Count.ShouldBe(0);
        cut.FindAll("h2").Count.ShouldBe(1);
    }

    [Fact]
    public void Section_Icon_ShowsATileAboveTheEyebrow()
    {
        UseShieldIcon();
        var cut = RenderBlocks("blocks:\n  - { type: section, icon: shield, eyebrow: E, title: T }\n");

        var header = cut.Find(".osirion-section-header");
        header.FirstElementChild!.ClassList.ShouldContain("osirion-section-icon");
        header.FirstElementChild.GetAttribute("aria-hidden").ShouldBe("true");
    }

    [Fact]
    public void Section_UnknownIcon_ShowsNoTile()
    {
        var cut = RenderBlocks("blocks:\n  - { type: section, icon: missing, title: T }\n");

        cut.FindAll(".osirion-section-icon").Count.ShouldBe(0);
    }
}
