namespace Osirion.Blazor.Cms.Domain.ContentBlocks;

/// <summary>The band style of a block (<c>variant</c>).</summary>
public enum ContentBlockVariant
{
    /// <summary>The page's own background (<c>default</c>).</summary>
    Default,

    /// <summary>A lightly tinted band (<c>tinted</c>).</summary>
    Tinted,

    /// <summary>A dark band (<c>dark</c>).</summary>
    Dark,

    /// <summary>
    /// A full-width rounded band in the accent colour, with light text and subtle circle decorations (<c>accent</c>);
    /// meant for a closing call to action.
    /// </summary>
    Accent,
}

/// <summary>How a hero lays out its copy (<c>layout</c>).</summary>
public enum ContentBlockHeroLayout
{
    /// <summary>The copy on one side and the image or aside on the other (<c>split</c>). The default.</summary>
    Split,

    /// <summary>
    /// The copy centred, the eyebrow shown as a pill with a dot, and the <c>preview</c> full width under it
    /// (<c>centered</c>).
    /// </summary>
    Centered,
}

/// <summary>How a cards block shows its items (<c>style</c>).</summary>
public enum ContentBlockCardsStyle
{
    /// <summary>Framed cards (<c>default</c>).</summary>
    Default,

    /// <summary>Compact centred items with an icon, a short title and one line, without a card frame (<c>pillars</c>).</summary>
    Pillars,
}

/// <summary>How a steps block shows its steps (<c>style</c>).</summary>
public enum ContentBlockStepsStyle
{
    /// <summary>A numbered list (<c>default</c>).</summary>
    Default,

    /// <summary>Cards with a large faded number, 01, 02 and so on (<c>cards</c>).</summary>
    Cards,
}

/// <summary>The frame drawn around an image (<c>frame</c>).</summary>
public enum ContentBlockImageFrame
{
    /// <summary>A product window with a bar and a shadow (<c>window</c>).</summary>
    Window,

    /// <summary>A rounded frame with an accent block offset behind it (<c>offset</c>).</summary>
    Offset,
}

/// <summary>The tone of a record's status (<c>tone</c>).</summary>
public enum ContentBlockTone
{
    /// <summary>No judgement (<c>neutral</c>).</summary>
    Neutral,

    /// <summary>A good outcome (<c>success</c>).</summary>
    Success,

    /// <summary>Needs attention (<c>warning</c>).</summary>
    Warning,

    /// <summary>A refusal or a failure (<c>danger</c>).</summary>
    Danger,

    /// <summary>Information (<c>info</c>).</summary>
    Info,
}

/// <summary>The side a split block's aside is shown on (<c>aside_position</c>).</summary>
public enum ContentBlockAsidePosition
{
    /// <summary>After the copy, on the right in a left-to-right language (<c>end</c>).</summary>
    End,

    /// <summary>Before the copy (<c>start</c>).</summary>
    Start,
}

/// <summary>Whether a content item with blocks also renders its Markdown body (<c>body</c>).</summary>
public enum ContentBodyPlacement
{
    /// <summary>Only the blocks render; the body is not shown. The default when <c>body</c> is not set.</summary>
    Omitted,

    /// <summary>The body renders after the blocks (<c>body: after</c>).</summary>
    AfterBlocks,
}
