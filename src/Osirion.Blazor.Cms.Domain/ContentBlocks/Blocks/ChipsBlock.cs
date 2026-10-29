namespace Osirion.Blazor.Cms.Domain.ContentBlocks;

/// <summary>A titled row of short labels shown as rounded chips, such as the systems a product connects to (<c>type: chips</c>).</summary>
public sealed record ChipsBlock : ContentBlock
{
    /// <summary>Gets the labels, in order (<c>items</c>); never empty on a parsed block.</summary>
    public IReadOnlyList<string> Items { get; init; } = [];

    /// <summary>
    /// Gets whether the chips scroll slowly in one row (<c>marquee</c>). A reader who prefers reduced motion sees them
    /// wrapped and still.
    /// </summary>
    public bool Marquee { get; init; }
}
