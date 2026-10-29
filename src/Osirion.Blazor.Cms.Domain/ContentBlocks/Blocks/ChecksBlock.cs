namespace Osirion.Blazor.Cms.Domain.ContentBlocks;

/// <summary>A titled grid of short check-marked items, such as the industries a product is built for (<c>type: checks</c>).</summary>
public sealed record ChecksBlock : ContentBlock
{
    /// <summary>The number of columns when <c>columns</c> is not set.</summary>
    public const int DefaultColumns = 3;

    /// <summary>Gets the number of columns on a wide screen (<c>columns</c>): 2, 3 or 4.</summary>
    public int Columns { get; init; } = DefaultColumns;

    /// <summary>Gets the items, in order (<c>items</c>); never empty on a parsed block.</summary>
    public IReadOnlyList<string> Items { get; init; } = [];
}
