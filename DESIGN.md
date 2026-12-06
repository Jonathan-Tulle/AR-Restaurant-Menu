# DESIGN.md: La Table Bistro (AR Restaurant Menu)

## Product & Audience
- **Product:** La Table Bistro, AR Interactive Restaurant Menu (Unity 3D & AR Tabletop Preview)
- **Audience:** Restaurant guests inspecting real-scale (1:1, 22 cm plate) dishes, calories, allergens, and placing simulated table orders.
- **Visual Language:** Warm Natural Minimalist Editorial Bistro. Inspired by tactile linen printed menus resting beside a warmly lit wooden dining table.

## Dials
- `Dial: ENERGY 1 / RHYTHM 2 / MOTION 1`
  - **ENERGY 1 (Calm):** Uncluttered paper-like menu panels that let the 3D culinary dish remain the unmistakable focal point.
  - **RHYTHM 2 (Balanced):** Asymmetric desktop framing (editorial menu sheet on left, open 3D tabletop stage center/right, structured detail column on right) that reflows cleanly on portrait screens.
  - **MOTION 1 (Hover & direct transitions):** Calm hover/press/focus feedback and smooth camera framing between Home and Studio; zero endless pulse/bounce loops.

## Palette (WCAG AA Verified via contrast-check.py)
- **Neutrals:**
  - Warm Linen Panel: `#F7F4EE`
  - Alabaster Sub-surface: `#ECE7DD`
  - Selected Sand: `#E7DDD0`
  - Stone Hairline Border: `#8A8175` (3.49:1 on `#F7F4EE`)
  - Primary Espresso Ink: `#1F1D1A` (15.32:1 on `#F7F4EE`, 13.64:1 on `#ECE7DD`, 12.53:1 on `#E7DDD0`)
  - Secondary Stone Ink: `#57524A` (7.06:1 on `#F7F4EE`, 6.29:1 on `#ECE7DD`, 5.77:1 on `#E7DDD0`)
  - Warm Walnut Stage / Top Bar: `#1E1B18` (Linen text 15.61:1, Muted Sand `#C9C1B4` 9.61:1)
  - Off-White Button Text: `#FAF8F5`
- **Core Colors (2):**
  - Espresso Dark Control: `#2C2723` (13.94:1 with `#FAF8F5`)
  - Sage Olive Status: `#34563D` (7.79:1 with `#FAF8F5`, 7.52:1 on `#F7F4EE`)
- **Deliberate Accent (1):**
  - Terracotta Clay: `#A3441F` (5.82:1 with `#FAF8F5`, 5.62:1 on `#F7F4EE`, 4.60:1 on `#E7DDD0`), reserved strictly for primary actions, active tab, and price highlight.
  - Warm Clay (on dark bar): `#E08B63` (6.56:1 on `#1E1B18`)
- **Semantic Destructive (Remove / Alert Count only):**
  - Deep Rust: `#9E2A2B` (7.03:1 with `#FAF8F5`)

## Radius & Elevation Hierarchy
- **Panels & Modals:** 8 px crisp corners with 1 px hairline border (no frosted glass blur, no large floating drop shadows).
- **Interactive Buttons & List Cards:** 6 px corners, minimum 44 px tap target height.
- **Category / Code Tags:** 4 px architectural stamps (never uniform pill capsules).
- **Hairline Dividers:** 1 px structural rules separating masthead, nutrition facts, and billing totals.

## Typography & Copy Rules
- **Unity Runtime UI:** Clean crisp sans-serif (`LegacyRuntime.ttf` / OS sans) in calm Title/Sentence case, zero decorative drop shadows, zero em dashes, zero buzzwords.
- **AR Marker Cards (Print/PNG):** Editorial Georgia Serif for restaurant masthead & dish titles paired with clean Segoe UI / Bahnschrift sans-serif for marker codes (`MKR-01`..`MKR-10`), nutrition, and scan guidance.

## Identity Motif
- Warm linen paper sheet framed by fine stone hairline borders, anchored by a subtle terracotta accent mark on the active state and dish price.
