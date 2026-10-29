using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;
using Osirion.Blazor.Components;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// Renders a <see cref="SplitBlock"/> as an <see cref="OsirionSplitSection"/> in a section band: the heading (icon tile,
/// eyebrow, title, description) and the Markdown copy on one side, and the aside block, rendered by its own renderer,
/// on the side <c>aside_position</c> names. The heading sits in the copy's column, so it reads with the copy and the
/// aside stands beside both.
/// </summary>
internal sealed class SplitBlockRenderer : ContentBlockRenderer<SplitBlock>
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var split = Model;
        RenderFragment? copy = string.IsNullOrWhiteSpace(split.Markdown) ? null : SectionBlockRenderer.Copy(Context, split.Markdown);
        RenderFragment? column = string.IsNullOrWhiteSpace(split.Title) ? copy : columnBuilder =>
        {
            columnBuilder.AddContent(0, BlockSection.Header(split, Context, Context.Icon(split.Icon)));
            columnBuilder.AddContent(1, copy);
        };

        BlockSection.RenderBand(builder, split, Context, content =>
        {
            content.OpenComponent<OsirionSplitSection>(0);
            if (column is not null)
            {
                content.AddComponentParameter(1, nameof(OsirionSplitSection.Content), column);
            }

            if (split.Aside is { } aside)
            {
                content.AddComponentParameter(2, nameof(OsirionSplitSection.Aside), Context.RenderAside(aside));
            }

            content.AddComponentParameter(3, nameof(OsirionSplitSection.AsidePosition), Position(split.AsidePosition));
            content.CloseComponent();
        });
    }

    private static SplitAsidePosition Position(ContentBlockAsidePosition position) =>
        position == ContentBlockAsidePosition.Start ? SplitAsidePosition.Start : SplitAsidePosition.End;
}
