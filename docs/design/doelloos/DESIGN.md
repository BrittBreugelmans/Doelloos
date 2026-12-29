---
name: Doelloos
colors:
  surface: '#1E293B'
  surface-dim: '#0b1326'
  surface-bright: '#31394d'
  surface-container-lowest: '#060e20'
  surface-container-low: '#131b2e'
  surface-container: '#171f33'
  surface-container-high: '#222a3d'
  surface-container-highest: '#2d3449'
  on-surface: '#dae2fd'
  on-surface-variant: '#bccbb9'
  inverse-surface: '#dae2fd'
  inverse-on-surface: '#283044'
  outline: '#869585'
  outline-variant: '#3d4a3d'
  surface-tint: '#4ae176'
  primary: '#4be277'
  on-primary: '#003915'
  primary-container: '#22c55e'
  on-primary-container: '#004b1e'
  inverse-primary: '#006e2f'
  secondary: '#ffb3ad'
  on-secondary: '#68000a'
  secondary-container: '#a40217'
  on-secondary-container: '#ffaea8'
  tertiary: '#ffb5ab'
  on-tertiary: '#60130d'
  tertiary-container: '#ff8b7c'
  on-tertiary-container: '#76231b'
  error: '#ffb4ab'
  on-error: '#690005'
  error-container: '#93000a'
  on-error-container: '#ffdad6'
  primary-fixed: '#6bff8f'
  primary-fixed-dim: '#4ae176'
  on-primary-fixed: '#002109'
  on-primary-fixed-variant: '#005321'
  secondary-fixed: '#ffdad7'
  secondary-fixed-dim: '#ffb3ad'
  on-secondary-fixed: '#410004'
  on-secondary-fixed-variant: '#930013'
  tertiary-fixed: '#ffdad5'
  tertiary-fixed-dim: '#ffb4a9'
  on-tertiary-fixed: '#410001'
  on-tertiary-fixed-variant: '#7f2a21'
  background: '#0b1326'
  on-background: '#dae2fd'
  surface-variant: '#2d3449'
  red-text-on-dark: '#F87171'
  main-text: '#F8FAFC'
  muted-text: '#94A3B8'
typography:
  display-lg:
    fontFamily: Patrick Hand
    fontSize: 64px
    fontWeight: '400'
    lineHeight: 72px
    letterSpacing: -0.02em
  display-lg-mobile:
    fontFamily: Patrick Hand
    fontSize: 48px
    fontWeight: '400'
    lineHeight: 56px
    letterSpacing: -0.02em
  headline-lg:
    fontFamily: Patrick Hand
    fontSize: 32px
    fontWeight: '400'
    lineHeight: 40px
    letterSpacing: -0.01em
  headline-md:
    fontFamily: Patrick Hand
    fontSize: 24px
    fontWeight: '400'
    lineHeight: 32px
  headline-sm:
    fontFamily: Patrick Hand
    fontSize: 20px
    fontWeight: '400'
    lineHeight: 28px
  title-lg:
    fontFamily: Patrick Hand
    fontSize: 18px
    fontWeight: '400'
    lineHeight: 24px
  title-md:
    fontFamily: Patrick Hand
    fontSize: 16px
    fontWeight: '400'
    lineHeight: 24px
  body-lg:
    fontFamily: Patrick Hand
    fontSize: 16px
    fontWeight: '400'
    lineHeight: 24px
  body-md:
    fontFamily: Patrick Hand
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  label-lg:
    fontFamily: Patrick Hand
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  label-md:
    fontFamily: Patrick Hand
    fontSize: 12px
    fontWeight: '400'
    lineHeight: 16px
    letterSpacing: 0.02em
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  gutter: 0.75rem
  margin: 1rem
  space-xs: 0.25rem
  space-sm: 0.5rem
  space-md: 1rem
  space-lg: 1.5rem
  space-xl: 2rem
---

## Brand & Style

This design system shapes a calm, modern, mobile-first darts scoring web app built for dim pubs and casual or league play. The interface prioritizes effortless legibility at arm's length, one-handed thumb ergonomics, and zero visual fatigue in low-light environments.

- **Personality:** Calm, focused, utilitarian, and unhurried.
- **Target Audience:** Darts players in dim pubs, bars, and home game rooms who need fast, error-free score entry without squinting or distracting animations.
- **Emotional Response:** Quiet confidence, clarity, and focus—letting the physical game and camaraderie take center stage.
- **Design Style:** **Minimalism** paired with **Modern** precision. Surfaces are flat, crisp, and high-contrast, with zero gradients, zero glow, and zero neon effects.

## Colors

The palette draws directly from the classic dartboard—midnight navy, crisp white, dartboard green, and dartboard red—tuned for dim-room comfort and strict **WCAG 2.2 AA** compliance (minimum **4.5:1** contrast for text, **3:1** for control borders and icons).

### Core Tokens
- **Background (`#0F172A`):** Midnight navy canvas for the primary app background.
- **Surface (`#1E293B`):** Elevated slate-navy for cards, player rows, and bottom sheets.
- **Primary Accent (`#22C55E`):** Dartboard green. Reserved exclusively for the single main action button per screen, the active player indicator, and progress bars.
- **Secondary Accent (`#EF4444`):** Dartboard red. Reserved strictly for `"Bust!"` states, errors, delete/undo actions, and subtle dartboard accents. Never use red for standard buttons or navigation.
- **Red Text on Dark (`#F87171`):** High-contrast coral-red for error messages and `"Bust!"` labels on `#0F172A` or `#1E293B`.
- **Main Text (`#F8FAFC`):** Crisp off-white for primary copy and scores.
- **Muted Text (`#94A3B8`):** Cool slate for secondary labels, leg counts, and metadata.
- **Control Borders (`#94A3B8`):** Used for input outlines, unselected checkboxes/radios, and secondary button borders to guarantee 3:1+ contrast.

### Usage Rules
- **Button Text:** Text on `#22C55E` (green) or `#EF4444` (red) buttons must always be `#0F172A` (midnight navy), never white.
- **Sparse Accents:** Keep most of the screen in `#0F172A`, `#1E293B`, and neutral text.
- **No Color Alone:** Always pair color states with a text label or icon (e.g., `"Your turn"` badge or `"Bust!"` warning icon).
- **Flat Surfaces:** No gradients, drop glows, or neon effects.

## Typography

**Patrick Hand** is used as the primary font across all headlines, scores, body copy, controls, and metadata, bringing an approachable, chalkboard-inspired legibility to the interface.

- **Tabular Numerals (`tabular-nums`):** Apply `font-variant-numeric: tabular-nums` to all scores, leg/set counters, checkout suggestions, and numeric keypad keys so digits align vertically and never shift during rapid entry.
- **Mobile Scaling:** Use `display-lg-mobile` (`48px`) for primary remaining scores on phone screens and `display-lg` (`64px`) on tablet/desktop viewports.

## Layout & Spacing

This design system uses a **mobile-first fluid grid** designed for one-handed operation in dim lighting.

- **Mobile (`< 640px`):** 4-column fluid grid with `0.75rem` (`12px`) gutters and `1rem` (`16px`) outer margins. The active scoreboard sits in the upper half, while the numeric keypad and primary action button are anchored in the lower thumb zone.
- **Tablet (`640px – 1024px`):** 8-column fluid grid with `1rem` gutters and `1.5rem` margins.
- **Desktop (`> 1024px`):** 12-column grid constrained to a centered `48rem` (`768px`) max-width container so the keypad and player cards remain compact and scannable.
- **Touch Targets:** Every interactive element—keypad keys, modifier toggles, and list actions—must meet a minimum **44×44 px** hit area, with keypad buttons sized to at least `56px` tall.

## Elevation & Depth

Depth is communicated strictly through **tonal layers** and **low-contrast outlines**—never drop shadows, blurs, or glows.

- **Base Canvas (`#0F172A`):** The deepest layer for the app shell.
- **Elevated Surface (`#1E293B`):** Used for player scorecards, modal sheets, and keypad containers to separate them cleanly from the background.
- **Crisp Outlines:** Interactive controls use `1px` solid `#94A3B8` borders for clear 3:1+ visibility. Active player cards use a `2px` `#22C55E` border paired with a `"Your turn"` badge.

## Shapes

A **Rounded (`2`)** shape language (`0.5rem` default radius, `1rem` for `rounded-lg`, `1.5rem` for `rounded-xl`) gives buttons, keypad keys, and player cards a calm, tactile, modern feel without appearing overly playful.

## Components

- **Buttons:**
  - *Primary:* `#22C55E` fill, `#0F172A` text, `0.5rem` radius, minimum `48px` height. Limit to **one** primary green button per screen (e.g., `"Submit Score"` or `"Start Match"`).
  - *Secondary:* `#1E293B` fill, `1px` `#94A3B8` border, `#F8FAFC` text.
  - *Destructive:* `#EF4444` fill with `#0F172A` text (or `#1E293B` fill with `#F87171` text/icon and `#EF4444` border), used only for `"Delete"` or `"Undo"` actions.
- **Scoreboard & Player Cards:** `#1E293B` surface with `1rem` padding. The active player card adds a `2px` `#22C55E` border and a `"Your turn"` pill with a directional icon. Remaining score uses `display-lg-mobile` with `tabular-nums`.
- **Numeric Keypad:** 3×4 or 4×4 thumb-friendly grid (`0.5rem` gap), `56px+` button height, `#1E293B` keys with `#F8FAFC` `headline-sm` `tabular-nums` labels.
- **Chips & Status Badges:**
  - *Active / Turn:* `#22C55E` fill, `#0F172A` text, paired with an icon.
  - *Bust / Error:* `#EF4444` border or fill with `#F87171` text on dark (or `#0F172A` on `#EF4444`), paired with a warning icon and `"Bust!"` label.
- **Input Fields:** `#0F172A` or `#1E293B` fill, `1px` `#94A3B8` border, `#F8FAFC` text, `#94A3B8` placeholder, minimum `44px` height.
- **Checkboxes & Radio Buttons:** Minimum `44×44 px` touch target wrapper around a `20px` control with `#94A3B8` unselected border and `#22C55E` selected fill with `#0F172A` checkmark.
- **Lists:** `#1E293B` rows separated by `1px` `#334155` dividers, `1rem` horizontal padding, and `44px+` row height.