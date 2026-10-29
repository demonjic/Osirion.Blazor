using Microsoft.AspNetCore.Components;
using Osirion.Blazor.Core.Models;

namespace Osirion.Blazor.Components;

/// <summary>
/// Numbered steps for a "how it works" section: side by side on wide screens, stacked on narrow ones or when
/// <see cref="Vertical"/> is set. It renders an ordered list without script.
/// </summary>
public partial class OsirionSteps
{
    /// <summary>
    /// The steps, in order. Required; with no steps nothing is rendered.
    /// </summary>
    [Parameter, EditorRequired]
    public IReadOnlyList<StepItem> Items { get; set; } = [];

    /// <summary>
    /// Whether the steps are always stacked, with a line joining their numbers; otherwise they sit side by side on
    /// wide screens.
    /// </summary>
    [Parameter]
    public bool Vertical { get; set; }

    /// <summary>
    /// How the steps are shown: a numbered list (the default) or <see cref="StepsAppearance.Cards"/>, cards with a large
    /// faded number in the corner. Cards sit side by side whatever <see cref="Vertical"/> says.
    /// </summary>
    [Parameter]
    public StepsAppearance Appearance { get; set; } = StepsAppearance.List;

    private string GetStepsClass()
    {
        var classes = (Appearance, Vertical) switch
        {
            (StepsAppearance.Cards, _) => "osirion-steps osirion-steps-cards",
            (_, true) => "osirion-steps osirion-steps-vertical",
            _ => "osirion-steps",
        };
        return string.IsNullOrWhiteSpace(Class) ? classes : $"{classes} {Class}";
    }
}
