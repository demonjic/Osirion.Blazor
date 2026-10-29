using Osirion.Blazor.Cms.Domain.ContentBlocks;
using Osirion.Blazor.Cms.Domain.Exceptions;
using Osirion.Blazor.Cms.Domain.ValueObjects;
using Shouldly;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Osirion.Blazor.Cms.Domain.Tests.ContentBlocks;

/// <summary>
/// The keys and blocks added by the second version of the content blocks: hero layout, preview and chips, card badge,
/// cards and steps styles, the accent band, image frames, the icon of a section or split, and the chips and checks
/// blocks. Each test of a default is a guard: a file that does not use a new key reads as it did before.
/// </summary>
public class ContentBlockParserVersion2Tests
{
    private const string SourcePath = "en/home.md";

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private static ContentBlockSet Parse(string yaml) =>
        ContentBlockParser.Parse(Deserializer.Deserialize<FrontMatter>(yaml), SourcePath);

    private static T Single<T>(string yaml) where T : ContentBlock =>
        Parse(yaml).Blocks.ShouldHaveSingleItem().ShouldBeOfType<T>();

    private static string Problems(string yaml) =>
        Should.Throw<ContentBlockException>(() => Parse(yaml)).Message;

    [Fact]
    public void Parse_HeroWithTheNewKeys_ReadsLayoutPreviewAndChips()
    {
        var hero = Single<HeroBlock>("""
            blocks:
              - type: hero
                layout: centered
                title: "The platform for *industrial operations*"
                chips: ["Cloud or on premises", "Your systems stay"]
                preview:
                  type: image
                  src: "/images/product/dashboard.webp"
                  alt: "The dashboard"
            """);

        hero.Layout.ShouldBe(ContentBlockHeroLayout.Centered);
        hero.Chips.ShouldBe(["Cloud or on premises", "Your systems stay"]);
        var preview = hero.Preview.ShouldBeOfType<ImageBlock>();
        preview.Src.ShouldBe("/images/product/dashboard.webp");
        preview.Frame.ShouldBeNull();
    }

    [Fact]
    public void Parse_HeroWithoutTheNewKeys_KeepsTheSplitLayout_Guard()
    {
        var hero = Single<HeroBlock>("blocks:\n  - type: hero\n    title: \"Plain\"\n");

        hero.Layout.ShouldBe(ContentBlockHeroLayout.Split);
        hero.Preview.ShouldBeNull();
        hero.Chips.ShouldBeEmpty();
    }

    [Fact]
    public void Parse_HeroPreviewOfAnotherType_IsAProblem()
    {
        Problems("""
            blocks:
              - type: hero
                title: "Hero"
                preview: { type: record, title: "Night shift" }
            """).ShouldContain("blocks[0].preview.type: 'record' cannot be used here; use one of: image, component");
    }

    [Fact]
    public void Parse_UnknownLayout_IsAProblem()
    {
        Problems("blocks:\n  - type: hero\n    title: \"Hero\"\n    layout: wide\n")
            .ShouldContain("blocks[0].layout: 'wide' is not one of: split, centered");
    }

    [Fact]
    public void Parse_CardsWithBadgeAndPillars_ReadsThem()
    {
        var cards = Single<CardsBlock>("""
            blocks:
              - type: cards
                style: pillars
                items:
                  - { title: "Know who is on site", badge: "CFO", icon: users }
            """);

        cards.Style.ShouldBe(ContentBlockCardsStyle.Pillars);
        cards.Items.ShouldHaveSingleItem().Badge.ShouldBe("CFO");
    }

    [Fact]
    public void Parse_CardsAndStepsWithoutStyle_KeepTheirDefaults_Guard()
    {
        var set = Parse("""
            blocks:
              - type: cards
                items: [{ title: "Card" }]
              - type: steps
                items: [{ title: "Step" }]
            """);

        var cards = set.Blocks[0].ShouldBeOfType<CardsBlock>();
        cards.Style.ShouldBe(ContentBlockCardsStyle.Default);
        cards.Items[0].Badge.ShouldBeNull();
        set.Blocks[1].ShouldBeOfType<StepsBlock>().Style.ShouldBe(ContentBlockStepsStyle.Default);
    }

    [Fact]
    public void Parse_StepsAsCards_ReadsTheStyle()
    {
        Single<StepsBlock>("blocks:\n  - type: steps\n    style: cards\n    items: [{ title: \"Define\" }]\n")
            .Style.ShouldBe(ContentBlockStepsStyle.Cards);
    }

    [Fact]
    public void Parse_AccentVariant_IsAllowedOnACallToAction()
    {
        Single<CtaBlock>("blocks:\n  - type: cta\n    variant: accent\n    title: \"Book a demo\"\n")
            .Variant.ShouldBe(ContentBlockVariant.Accent);
    }

    [Theory]
    [InlineData("window", ContentBlockImageFrame.Window)]
    [InlineData("offset", ContentBlockImageFrame.Offset)]
    public void Parse_ImageFrame_ReadsTheFrame(string frame, ContentBlockImageFrame expected)
    {
        Single<ImageBlock>($"blocks:\n  - type: image\n    src: \"/a.webp\"\n    alt: \"A\"\n    frame: {frame}\n")
            .Frame.ShouldBe(expected);
    }

    [Fact]
    public void Parse_UnknownFrame_IsAProblem()
    {
        Problems("blocks:\n  - type: image\n    src: \"/a.webp\"\n    alt: \"A\"\n    frame: polaroid\n")
            .ShouldContain("blocks[0].frame: 'polaroid' is not one of: window, offset");
    }

    [Fact]
    public void Parse_SectionAndSplitIcon_ReadsTheName()
    {
        var set = Parse("""
            blocks:
              - type: section
                icon: door-open
                title: "Access"
              - type: split
                icon: clock
                title: "Attendance"
            """);

        set.Blocks[0].ShouldBeOfType<SectionBlock>().Icon.ShouldBe("door-open");
        set.Blocks[1].ShouldBeOfType<SplitBlock>().Icon.ShouldBe("clock");
    }

    [Fact]
    public void Parse_ChipsBlock_ReadsItemsAndMarquee()
    {
        var chips = Single<ChipsBlock>("""
            blocks:
              - type: chips
                title: "Your systems stay. *Hexavera connects them.*"
                marquee: true
                items: ["SAP SuccessFactors", "Hikvision"]
            """);

        chips.Marquee.ShouldBeTrue();
        chips.Items.ShouldBe(["SAP SuccessFactors", "Hikvision"]);
    }

    [Fact]
    public void Parse_ChipsWithoutMarquee_IsStill()
    {
        Single<ChipsBlock>("blocks:\n  - type: chips\n    items: [\"ERP\"]\n").Marquee.ShouldBeFalse();
    }

    [Fact]
    public void Parse_ChipsOrChecksWithoutItems_IsAProblem()
    {
        var message = Problems("blocks:\n  - type: chips\n  - type: checks\n    items: []\n");

        message.ShouldContain("blocks[0].items: needs at least one item");
        message.ShouldContain("blocks[1].items: needs at least one item");
    }

    [Fact]
    public void Parse_MarqueeThatIsNotASwitch_IsAProblem()
    {
        Problems("blocks:\n  - type: chips\n    marquee: often\n    items: [\"ERP\"]\n")
            .ShouldContain("blocks[0].marquee: 'often' is not one of: true, false");
    }

    [Fact]
    public void Parse_ChecksBlock_ReadsColumnsAndItems()
    {
        var checks = Single<ChecksBlock>("""
            blocks:
              - type: checks
                columns: 4
                items: ["Food and beverage", "Manufacturing"]
            """);

        checks.Columns.ShouldBe(4);
        checks.Items.Count.ShouldBe(2);
        Single<ChecksBlock>("blocks:\n  - type: checks\n    items: [\"One\"]\n").Columns.ShouldBe(ChecksBlock.DefaultColumns);
    }

    [Fact]
    public void Map_TheNewTextValues_AreDerivedWithTheRest()
    {
        var set = Parse("""
            blocks:
              - type: hero
                title: "hero"
                chips: ["chip"]
                preview: { type: image, src: "/a.webp", alt: "alt" }
              - type: cards
                items: [{ title: "card", badge: "badge" }]
              - type: chips
                items: ["system"]
              - type: checks
                items: ["industry"]
            """);

        var mapped = ContentBlockText.Map(set, text => text.ToUpperInvariant()).Blocks;

        var hero = mapped[0].ShouldBeOfType<HeroBlock>();
        hero.Chips.ShouldBe(["CHIP"]);
        hero.Preview.ShouldBeOfType<ImageBlock>().Alt.ShouldBe("ALT");
        hero.Preview.ShouldBeOfType<ImageBlock>().Src.ShouldBe("/a.webp");
        mapped[1].ShouldBeOfType<CardsBlock>().Items[0].Badge.ShouldBe("BADGE");
        mapped[2].ShouldBeOfType<ChipsBlock>().Items.ShouldBe(["SYSTEM"]);
        mapped[3].ShouldBeOfType<ChecksBlock>().Items.ShouldBe(["INDUSTRY"]);
    }

    [Fact]
    public void Parse_AMisspeltNewKey_IsStillAProblem()
    {
        Problems("blocks:\n  - type: chips\n    items: [\"ERP\"]\n    marque: true\n")
            .ShouldContain("blocks[0].marque: is not a key of a chips block");
    }
}
