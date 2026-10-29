using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// Renders a <see cref="ChecksBlock"/> as a grid of short check-marked items in a section, in <c>columns</c> columns on
/// a wide screen and fewer on a narrow one. The check mark is drawn by CSS, so the list reads as plain items.
/// </summary>
internal sealed class ChecksBlockRenderer : ContentBlockRenderer<ChecksBlock>
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var checks = Model;
        var items = checks.Items.Select(Context.PlainText).Where(text => text.Length > 0).ToList();

        BlockSection.Render(builder, checks, Context, content =>
        {
            content.OpenElement(0, "ul");
            content.AddAttribute(1, "class", $"osirion-checks osirion-checks-columns-{checks.Columns}");
            foreach (var item in items)
            {
                content.OpenElement(2, "li");
                content.AddAttribute(3, "class", "osirion-check");
                content.AddContent(4, item);
                content.CloseElement();
            }

            content.CloseElement();
        });
    }
}
