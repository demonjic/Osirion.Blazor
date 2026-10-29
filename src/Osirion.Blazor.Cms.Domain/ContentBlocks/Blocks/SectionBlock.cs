namespace Osirion.Blazor.Cms.Domain.ContentBlocks;

/// <summary>A section with a heading and Markdown copy (<c>type: section</c>).</summary>
public sealed record SectionBlock : ContentBlock
{
    /// <summary>Gets the section's copy (<c>markdown</c>), block Markdown.</summary>
    public string? Markdown { get; init; }

    /// <summary>
    /// Gets the name of an icon from the site's icon set (<c>icon</c>), shown in an accent tile above the eyebrow. An
    /// unknown name shows no tile.
    /// </summary>
    public string? Icon { get; init; }
}
