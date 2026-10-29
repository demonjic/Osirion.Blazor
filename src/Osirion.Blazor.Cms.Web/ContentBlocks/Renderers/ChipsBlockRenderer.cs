using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// Renders a <see cref="ChipsBlock"/> as a list of rounded chips in a section. With <c>marquee: true</c> the row
/// scrolls slowly: the list is written once for screen readers and once more, hidden from them, so the loop has no gap;
/// a reader who prefers reduced motion sees the first list wrapped and still, and the copy is not shown.
/// </summary>
internal sealed class ChipsBlockRenderer : ContentBlockRenderer<ChipsBlock>
{
    private const string ListClass = "osirion-chips-list";

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var chips = Model;
        var items = chips.Items.Select(Context.PlainText).Where(text => text.Length > 0).ToList();

        BlockSection.Render(builder, chips, Context, content =>
        {
            content.OpenElement(0, "div");
            content.AddAttribute(1, "class", chips.Marquee ? "osirion-chips osirion-chips-marquee" : "osirion-chips");
            if (chips.Marquee)
            {
                content.OpenElement(2, "div");
                content.AddAttribute(3, "class", "osirion-chips-track");
                RenderList(content, items, hidden: false);
                RenderList(content, items, hidden: true);
                content.CloseElement();
            }
            else
            {
                RenderList(content, items, hidden: false);
            }

            content.CloseElement();
        });
    }

    private static void RenderList(RenderTreeBuilder builder, List<string> items, bool hidden)
    {
        builder.OpenElement(10, "ul");
        builder.AddAttribute(11, "class", hidden ? $"{ListClass} {ListClass}-copy" : ListClass);
        if (hidden)
        {
            builder.AddAttribute(12, "aria-hidden", "true");
        }

        foreach (var item in items)
        {
            builder.OpenElement(13, "li");
            builder.AddAttribute(14, "class", "osirion-chip");
            builder.AddContent(15, item);
            builder.CloseElement();
        }

        builder.CloseElement();
    }
}
