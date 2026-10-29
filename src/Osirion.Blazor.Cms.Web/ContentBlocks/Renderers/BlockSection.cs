using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;
using Osirion.Blazor.Components;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// The band the section-like blocks share: an <see cref="OsirionBaseSection"/> with the block's id, band style
/// (<c>variant</c>) and eyebrow, its title as the section heading and its description as inline Markdown, around the
/// block's own content.
/// </summary>
/// <remarks>
/// The title and description go in through <c>TitleContent</c> and <c>DescriptionContent</c>, never through
/// <c>Title</c> and <c>Description</c>, which the section writes as raw markup.
/// </remarks>
internal static class BlockSection
{
    /// <summary>Renders the band with <paramref name="content"/> inside.</summary>
    public static void Render(RenderTreeBuilder builder, ContentBlock block, ContentBlockContext context, RenderFragment? content) =>
        Render(builder, block, context, content, icon: null);

    /// <summary>Renders the band with <paramref name="icon"/> in a tile above the eyebrow and <paramref name="content"/> inside.</summary>
    public static void Render(RenderTreeBuilder builder, ContentBlock block, ContentBlockContext context, RenderFragment? content, RenderFragment? icon)
    {
        builder.OpenComponent<OsirionBaseSection>(0);
        builder.AddComponentParameter(1, nameof(OsirionBaseSection.Id), block.Id);
        builder.AddComponentParameter(2, nameof(OsirionBaseSection.Class), $"osirion-content-block osirion-content-block-{block.Type}");
        builder.AddComponentParameter(3, nameof(OsirionBaseSection.Variant), Variant(block.Variant));
        if (!string.IsNullOrWhiteSpace(block.Eyebrow))
        {
            builder.AddComponentParameter(4, nameof(OsirionBaseSection.Eyebrow), context.PlainText(block.Eyebrow));
        }

        if (!string.IsNullOrWhiteSpace(block.Title))
        {
            builder.AddComponentParameter(5, nameof(OsirionBaseSection.TitleContent), Heading(block, context));
        }

        if (!string.IsNullOrWhiteSpace(block.Description))
        {
            builder.AddComponentParameter(6, nameof(OsirionBaseSection.DescriptionContent), Description(block, context));
        }

        if (content is not null)
        {
            builder.AddComponentParameter(7, nameof(OsirionBaseSection.ChildContent), content);
        }

        if (icon is not null && !string.IsNullOrWhiteSpace(block.Title))
        {
            builder.AddComponentParameter(8, nameof(OsirionBaseSection.Icon), icon);
        }

        builder.CloseComponent();
    }

    /// <summary>Maps a block's <c>variant</c> to the band style of the section components.</summary>
    public static SectionVariant Variant(ContentBlockVariant variant) => variant switch
    {
        ContentBlockVariant.Tinted => SectionVariant.Tinted,
        ContentBlockVariant.Dark => SectionVariant.Dark,
        ContentBlockVariant.Accent => SectionVariant.Accent,
        _ => SectionVariant.Default,
    };

    /// <summary>
    /// Renders the band without its heading: a block that places its heading itself, such as a split block beside its
    /// aside, writes it with <see cref="Header"/>.
    /// </summary>
    public static void RenderBand(RenderTreeBuilder builder, ContentBlock block, ContentBlockContext context, RenderFragment content)
    {
        builder.OpenComponent<OsirionBaseSection>(0);
        builder.AddComponentParameter(1, nameof(OsirionBaseSection.Id), block.Id);
        builder.AddComponentParameter(2, nameof(OsirionBaseSection.Class), $"osirion-content-block osirion-content-block-{block.Type}");
        builder.AddComponentParameter(3, nameof(OsirionBaseSection.Variant), Variant(block.Variant));
        builder.AddComponentParameter(4, nameof(OsirionBaseSection.ChildContent), content);
        builder.CloseComponent();
    }

    /// <summary>
    /// The heading of a block written in its own column: the icon tile, the eyebrow, the title as an <c>h2</c> and the
    /// description, in a <c>div</c> with the class <c>osirion-content-block-header</c>, with the section's class names.
    /// </summary>
    public static RenderFragment Header(ContentBlock block, ContentBlockContext context, RenderFragment? icon) => builder =>
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", "osirion-content-block-header");
        if (icon is not null)
        {
            builder.OpenElement(2, "span");
            builder.AddAttribute(3, "class", "osirion-section-icon");
            builder.AddAttribute(4, "aria-hidden", "true");
            builder.AddContent(5, icon);
            builder.CloseElement();
        }

        if (!string.IsNullOrWhiteSpace(block.Eyebrow))
        {
            builder.OpenElement(6, "p");
            builder.AddAttribute(7, "class", "osirion-section-eyebrow");
            builder.AddContent(8, context.PlainText(block.Eyebrow));
            builder.CloseElement();
        }

        builder.AddContent(9, Heading(block, context));
        if (!string.IsNullOrWhiteSpace(block.Description))
        {
            builder.AddContent(10, Description(block, context));
        }

        builder.CloseElement();
    };

    private static RenderFragment Heading(ContentBlock block, ContentBlockContext context) => builder =>
    {
        builder.OpenElement(0, "h2");
        builder.AddAttribute(1, "class", "osirion-section-title");
        builder.AddContent(2, context.Title(block.Title));
        builder.CloseElement();
    };

    private static RenderFragment Description(ContentBlock block, ContentBlockContext context) => builder =>
    {
        builder.OpenElement(0, "p");
        builder.AddAttribute(1, "class", "osirion-section-description");
        builder.AddContent(2, context.InlineMarkdown(block.Description));
        builder.CloseElement();
    };
}
