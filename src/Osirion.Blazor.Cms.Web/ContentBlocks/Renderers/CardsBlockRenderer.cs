using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Osirion.Blazor.Cms.Domain.ContentBlocks;
using Osirion.Blazor.Components;

namespace Osirion.Blazor.Cms.Web.ContentBlocks.Renderers;

/// <summary>
/// Renders a <see cref="CardsBlock"/> as <see cref="OsirionFeatureCard"/>s in an <see cref="OsirionCardGrid"/>, in a
/// section. A card's <c>icon</c> is the icon the site registered under that name with
/// <see cref="ContentBlockOptions.AddIcon"/>, or none; its <c>items</c> are listed on the card. A card with a
/// <c>url</c> shows its read more link, with <c>link_text</c> as its text, and a <c>badge</c> shows above its title. The
/// content of a card starts at its top, so cards of different lengths line up. <c>style: pillars</c> renders compact
/// centred items (icon, title, one line) without a card frame, as many in a row as fit.
/// </summary>
internal sealed class CardsBlockRenderer : ContentBlockRenderer<CardsBlock>
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var cards = Model;
        RenderFragment grid = gridBuilder =>
        {
            foreach (var card in cards.Items)
            {
                RenderCard(gridBuilder, card);
            }
        };

        if (cards.Style == ContentBlockCardsStyle.Pillars)
        {
            BlockSection.Render(builder, cards, Context, RenderPillars);
            return;
        }

        BlockSection.Render(builder, cards, Context, content =>
        {
            content.OpenComponent<OsirionCardGrid>(0);
            content.AddComponentParameter(1, nameof(OsirionCardGrid.Columns), cards.Columns);
            content.AddComponentParameter(2, nameof(OsirionCardGrid.ChildContent), grid);
            content.CloseComponent();
        });
    }

    private void RenderPillars(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "ul");
        builder.AddAttribute(1, "class", "osirion-pillars");
        foreach (var card in Model.Items)
        {
            builder.OpenElement(2, "li");
            builder.SetKey(card);
            builder.AddAttribute(3, "class", "osirion-pillar");
            if (Context.Icon(card.Icon) is { } icon)
            {
                builder.OpenElement(4, "span");
                builder.AddAttribute(5, "class", "osirion-pillar-icon");
                builder.AddAttribute(6, "aria-hidden", "true");
                builder.AddContent(7, icon);
                builder.CloseElement();
            }

            builder.OpenElement(8, "p");
            builder.AddAttribute(9, "class", "osirion-pillar-title");
            builder.AddContent(10, Context.PlainText(card.Title));
            builder.CloseElement();
            if (!string.IsNullOrWhiteSpace(card.Description))
            {
                builder.OpenElement(11, "p");
                builder.AddAttribute(12, "class", "osirion-pillar-description");
                builder.AddContent(13, Context.PlainText(card.Description));
                builder.CloseElement();
            }

            if (Context.Link(card.Url) is { } url)
            {
                builder.OpenElement(14, "a");
                builder.AddAttribute(15, "class", "osirion-pillar-link");
                builder.AddAttribute(16, "href", url);
                builder.AddContent(17, string.IsNullOrWhiteSpace(card.LinkText) ? Context.PlainText(card.Title) : Context.PlainText(card.LinkText));
                builder.CloseElement();
            }

            builder.CloseElement();
        }

        builder.CloseElement();
    }

    private void RenderCard(RenderTreeBuilder builder, CardsBlockItem card)
    {
        builder.OpenComponent<OsirionFeatureCard>(0);
        builder.SetKey(card);
        builder.AddComponentParameter(1, nameof(OsirionFeatureCard.Title), Context.PlainText(card.Title));
        builder.AddComponentParameter(2, nameof(OsirionFeatureCard.Description), Context.PlainText(card.Description));
        builder.AddComponentParameter(8, nameof(OsirionFeatureCard.ContentAlignment), ContentAlignment.TopLeft);
        if (!string.IsNullOrWhiteSpace(card.Badge))
        {
            builder.AddComponentParameter(9, nameof(OsirionFeatureCard.Badge), Context.PlainText(card.Badge));
        }

        if (Context.Icon(card.Icon) is { } icon)
        {
            builder.AddComponentParameter(3, nameof(OsirionFeatureCard.Icon), icon);
        }

        if (card.Items.Count > 0)
        {
            builder.AddComponentParameter(4, nameof(OsirionFeatureCard.Items), card.Items.Select(Context.PlainText).ToList());
        }

        if (Context.Link(card.Url) is { } url)
        {
            builder.AddComponentParameter(5, nameof(OsirionFeatureCard.Url), url);
            builder.AddComponentParameter(6, nameof(OsirionFeatureCard.ShowReadMoreLink), true);
            if (!string.IsNullOrWhiteSpace(card.LinkText))
            {
                builder.AddComponentParameter(7, nameof(OsirionFeatureCard.ReadMoreText), Context.PlainText(card.LinkText));
            }
        }

        builder.CloseComponent();
    }
}
