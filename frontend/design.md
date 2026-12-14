---
name: Vibrant Forest
colors:
  surface: "#f5fcec"
  surface-dim: "#d5dccd"
  surface-bright: "#f5fcec"
  surface-container-lowest: "#ffffff"
  surface-container-low: "#eff6e6"
  surface-container: "#e9f0e0"
  surface-container-high: "#e4ebdb"
  surface-container-highest: "#dee5d5"
  on-surface: "#171d14"
  on-surface-variant: "#3e4a39"
  inverse-surface: "#2c3228"
  inverse-on-surface: "#ecf3e3"
  outline: "#6e7b68"
  outline-variant: "#becab5"
  surface-tint: "#046e00"
  primary: "#046c00"
  on-primary: "#ffffff"
  primary-container: "#068800"
  on-primary-container: "#f8ffef"
  inverse-primary: "#6adf55"
  secondary: "#356a2a"
  on-secondary: "#ffffff"
  secondary-container: "#b3efa0"
  on-secondary-container: "#3a6e2e"
  tertiary: "#ad186d"
  on-tertiary: "#ffffff"
  tertiary-container: "#ce3787"
  on-tertiary-container: "#fffbff"
  error: "#ba1a1a"
  on-error: "#ffffff"
  error-container: "#ffdad6"
  on-error-container: "#93000a"
  primary-fixed: "#86fd6e"
  primary-fixed-dim: "#6adf55"
  on-primary-fixed: "#002200"
  on-primary-fixed-variant: "#025300"
  secondary-fixed: "#b6f2a3"
  secondary-fixed-dim: "#9bd689"
  on-secondary-fixed: "#012200"
  on-secondary-fixed-variant: "#1d5114"
  tertiary-fixed: "#ffd9e5"
  tertiary-fixed-dim: "#ffb0cf"
  on-tertiary-fixed: "#3d0023"
  on-tertiary-fixed-variant: "#8c0056"
  background: "#f5fcec"
  on-background: "#171d14"
  surface-variant: "#dee5d5"
typography:
  headline-lg:
    fontFamily: Roboto
    fontSize: 32px
    fontWeight: "500"
    lineHeight: 40px
  body-md:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: "400"
    lineHeight: 24px
  label-sm:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: "500"
    lineHeight: 16px
rounded:
  sm: 0.5rem
  DEFAULT: 1rem
  md: 1.5rem
  lg: 2rem
  xl: 3rem
  full: 9999px
spacing:
  gutter: 1rem
  margin: 1.5rem
  space-xs: 0.25rem
  space-sm: 0.5rem
  space-md: 1rem
  space-lg: 1.5rem
  space-xl: 2rem
---

# Vibrant Forest Design System

## Brand & Style

The **Vibrant Forest** design system adopts a vibrant, modern aesthetic centered around deep forest greens and striking magenta accents. Designed for high-impact visual experiences in a clean light color mode, it balances organic nature-inspired tones with futuristic vibrancy. The typography leverages Roboto for clean, readable headlines and body copy, complemented by Inter for precise, functional labels.

## Colors

The palette is built for a light mode experience, anchored by a deep seed color (`#0F9305`) and vibrant green primary tones.

- **Primary (`#089001`)**: Drives core interactive elements and primary actions.
- **Secondary (`#4e8441`)**: Supports complementary surfaces and grouped elements.
- **Tertiary (`#db4291`)**: Provides a striking accent contrast for highlights and focal points.
- **Neutral (`#72796c`)**: Muted green-grays for structural borders, text, and neutral backgrounds.

## Typography

Typography utilizes **Roboto** for headlines and body text, ensuring high legibility and a contemporary geometric feel. **Inter** is reserved for labels and small technical UI elements to maximize clarity at smaller scales.

## Layout & Spacing

A flexible fluid grid system is employed, featuring 1rem gutters and 1.5rem outer margins. Component spacing scales consistently using a standard 0.5rem-based rhythm to maintain breathing room and structure across viewports.

## Elevation & Depth

Elevation is achieved primarily through tonal light layers and low-contrast outlines. Ambient shadows tinted with subtle green undertones provide tactile feedback for interactive components without breaking the clean, luminous aesthetic.

## Shapes

The design system uses a pill-shaped roundedness level of `3`, giving containers, cards, and buttons a friendly, modern 1rem corner radius, scaling up to 2rem for larger structural elements.

## Components

- **Buttons**: Feature pill-shaped corners (`rounded-3`) with primary green fills or striking accent outlines for high-contrast actions.
- **Cards**: Surface containers utilizing light neutral backgrounds with subtle borders.
- **Inputs**: Clean text fields with high-contrast text and clear focus states powered by the tertiary accent.
