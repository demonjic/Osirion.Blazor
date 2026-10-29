# HeroSection

Versatile hero section with background or side images, CTA buttons, metadata, and multiple layout variants. SSR-ready and framework-agnostic.

Basic usage

```razor
@using Osirion.Blazor.Components

<HeroSection 
    Title="Welcome"
    Subtitle="Build faster with Osirion"
    Summary="Modern, SSR-first Blazor components"
    PrimaryButtonText="Get Started"
    PrimaryButtonUrl="/docs"
    SecondaryButtonText="GitHub"
    SecondaryButtonUrl="https://github.com/demonjic/Osirion.Blazor" />
```

Background image

```razor
<HeroSection 
    Title="Transform Your Workflow"
    ImageUrl="/images/hero.jpg"
    UseBackgroundImage="true"
    TextColor="#fff"
    MinHeight="80vh"
    Alignment="Alignment.Center" />
```

Notes

- Variants: Hero, Jumbotron, Minimal.
- Alignment controls text alignment. ImagePosition applies when not using background images.
- As a background image, ImageUrl is written into `url('...')` with quotes, backslashes, parentheses and control characters CSS-escaped, so a URL taken from content front matter cannot add style declarations. Other URLs are written unchanged.
- Optional metadata: Author, PublishDate, ReadTime, ShowMetadata.
- From 4.3: `Eyebrow`, a plain-text label above the title (`osirion-hero-eyebrow`); `Highlights`, short phrases
  rendered as an `OsirionChecklist` under the summary (`osirion-hero-highlights`, empty phrases left out); and
  `FrameImage`, which puts the side image in a browser-like frame (`osirion-hero-image-framed` and a decorative
  `osirion-hero-image-frame-bar` with `aria-hidden`). With none of them set, the markup is unchanged.
- `Aside`, a `RenderFragment` shown beside the copy instead of the side image (`osirion-hero-aside`, and
  `osirion-hero-with-aside` on the section): on the right from 768px, below the copy on narrower screens. When `Aside`
  and `ImageUrl` are both set, the aside wins: the side image and `FrameImage` are not shown. A background image
  (`UseBackgroundImage`) still shows and keeps one column, so the aside sits below the copy. Unset, the markup is
  unchanged.
- From 4.5, for a marketing look, each unchanged when unset:
  - `EyebrowPill`: the eyebrow as a small pill with a dot before it (`osirion-hero-eyebrow-pill`, the dot
    `osirion-hero-eyebrow-dot` hidden from assistive technology); suits `Alignment="Alignment.Center"`.
  - `Chips`: short benefits under the buttons, as rounded chips with a check mark (`ul.osirion-hero-chips`), empty
    phrases left out.
  - `Preview`: a `RenderFragment` shown full width under the copy in a window frame with a bar and a shadow
    (`osirion-hero-preview`, `osirion-hero-with-preview` on the section), such as a product screenshot.
  - `OffsetImage`: the side image in a rounded frame with an accent block offset behind it, up and to the end
    (`osirion-hero-image-offset`); `FrameImage` wins when both are set.
  - Tokens: `--osirion-hero-background-image` (a gradient over the background colour), `--osirion-hero-title-max`,
    `--osirion-hero-title-line-height`, `--osirion-heading-font-weight`, `--osirion-heading-letter-spacing`,
    `--osirion-heading-color`, `--osirion-hero-pill-background`, `-border-color`, `-color` and `-dot-color`,
    `--osirion-chip-background`, `-border-color`, `-color` and `-check-color`, `--osirion-hero-preview-max-width`,
    `-radius` and `-shadow`, and `--osirion-image-offset-color`, `-x`, `-y`, `-radius` and `-shadow`.
  - A title, subtitle or summary given as `TitleContent`, `SubtitleContent` or `SummaryContent` with the classes
    `osirion-hero-title`, `osirion-hero-subtitle` and `osirion-hero-summary` takes the same look as the built-in ones.
- The buttons take the framework's large primary and secondary classes (`ButtonClasses.Primary` and
  `ButtonClasses.Secondary`, the same as `OsirionCallToActionSection`). Both carry `osirion-hero-button`, plus
  `osirion-hero-button-primary` or `osirion-hero-button-secondary`. Up to 4.2.0 the secondary button had the outlined
  primary classes and the `-primary` hook; select `osirion-hero-button` for a rule meant for both buttons.
- The default MinHeight (60vh) comes from `.osirion-hero-section` in the stylesheet, so a hero with default settings writes no `style` attribute and needs nothing in a Content Security Policy. Another MinHeight, a BackgroundColor, TextColor, background ImageUrl or Style is written inline as before.
