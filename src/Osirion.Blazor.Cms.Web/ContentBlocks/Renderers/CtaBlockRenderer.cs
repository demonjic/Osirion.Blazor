using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;
using Osirion.Blazor.Components;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// Renders a <see cref="CtaBlock"/> as an <see cref="OsirionCallToActionSection"/> in the block's band
/// (<c>variant</c>), with the title's highlighted phrase. The section takes its description as text, so inline Markdown
/// in it is shown as plain text.
/// </summary>
internal sealed class CtaBlockRenderer : ContentBlockRenderer<CtaBlock>
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var cta = Model;
        builder.OpenComponent<OsirionCallToActionSection>(0);
        if (cta.Id is not null)
        {
            builder.AddComponentParameter(1, "id", cta.Id);
        }

        builder.AddComponentParameter(2, nameof(OsirionCallToActionSection.Title), Context.PlainText(cta.Title));
        if (!string.IsNullOrWhiteSpace(cta.Title))
        {
            builder.AddComponentParameter(8, nameof(OsirionCallToActionSection.TitleContent), Context.Title(cta.Title));
        }

        if (cta.Variant != ContentBlockVariant.Default)
        {
            builder.AddComponentParameter(9, nameof(OsirionCallToActionSection.Variant), BlockSection.Variant(cta.Variant));
        }

        builder.AddComponentParameter(3, nameof(OsirionCallToActionSection.Description), Context.PlainText(cta.Description));
        if (cta.PrimaryAction is { } primary && Context.Link(primary.Url) is { } primaryUrl)
        {
            builder.AddComponentParameter(4, nameof(OsirionCallToActionSection.PrimaryButtonText), Context.PlainText(primary.Text));
            builder.AddComponentParameter(5, nameof(OsirionCallToActionSection.PrimaryButtonUrl), primaryUrl);
        }

        if (cta.SecondaryAction is { } secondary && Context.Link(secondary.Url) is { } secondaryUrl)
        {
            builder.AddComponentParameter(6, nameof(OsirionCallToActionSection.SecondaryButtonText), Context.PlainText(secondary.Text));
            builder.AddComponentParameter(7, nameof(OsirionCallToActionSection.SecondaryButtonUrl), secondaryUrl);
        }

        builder.CloseComponent();
    }
}
