# Warm Earth Minimalism Style Guide

**Style Overview**:
A minimalist, warm **light theme** for restaurant management admin interface, centered on terracotta primary colors with generous whitespace and subtle surface color differences. The style creates boundaries through minimal contrast layers rather than borders or shadows, evoking natural warmth, refined restraint, and approachable professionalism.

## Colors
### Primary Colors
  - **primary-base**: `text-[#C4756B]` or `bg-[#C4756B]`
  - **primary-lighter**: `text-[#D99088]` or `bg-[#D99088]`
  - **primary-darker**: `text-[#A85D54]` or `bg-[#A85D54]`

### Background Colors

#### Structural Backgrounds

Choose based on layout type:

**For Vertical Layout** (Top Header + Optional Side Panels):
- **bg-nav-primary**: `bg-[hsla(22,28%,94%,1)]` - Top header
- **bg-nav-secondary**: `bg-[hsla(22,32%,96%,1)]` - Inner Left sidebar (if present)
- **bg-page**: `bg-[hsla(22,18%,98%,1)]` - Page background (bg of Main Content area)

**For Horizontal Layout** (Side Navigation + Optional Top Bar):
- **bg-nav-primary**: `bg-[hsla(22,28%,94%,1)]` - Left main sidebar
- **bg-nav-secondary**: `bg-[hsla(22,32%,96%,1)]` - Inner Top header (if present)
- **bg-page**: `bg-[hsla(22,18%,98%,1)]` - Page background (bg of Main Content area)

#### Container Backgrounds
For main content area. Adjust values when used on navigation backgrounds to ensure sufficient contrast.
- **bg-container-primary**: `bg-white`
- **bg-container-secondary**: `bg-[hsla(22,35%,97%,1)]`
- **bg-container-inset**: `bg-[#C4756B]/8`
- **bg-container-inset-strong**: `bg-[#A85D54]/12`

### Text Colors
- **color-text-primary**: `text-black/85`
- **color-text-secondary**: `text-black/65`
- **color-text-tertiary**: `text-black/45`
- **color-text-quaternary**: `text-black/28`
- **color-text-on-dark-primary**: `text-white/85` - Text on dark backgrounds and primary-base color surfaces
- **color-text-on-dark-secondary**: `text-white/60` - Text on dark backgrounds and primary-base color surfaces
- **color-text-link**: `text-[#C4756B]` - Links, text-only buttons without backgrounds, and clickable text in tables

### Functional Colors
Use **sparingly** to maintain a minimalist and neutral overall style. Used for the surfaces of text-only cards, simple cards, buttons, and tags.
  - **color-success-default**: `#9FB89A`
  - **color-success-light**: `#D8E5D6` - tag/label bg
  - **color-error-default**: `#D4958A` - alert banner bg
  - **color-error-light**: `#F5DDD9` - tag/label bg
  - **color-warning-default**: `#E8C89A` - tag/label bg
  - **color-warning-light**: `#F7EBDB` - tag/label bg, alert banner bg
  - **color-function-default**: `#7A8FA3`
  - **color-function-light**: `#D4DFE8` - tag/label bg

### Accent Colors
  - A secondary palette for occasional highlights and categorization. **Avoid overuse** to protect brand identity. Use **sparingly**.
  - **accent-amber-deep**: `text-[#D99B5C]` or `bg-[#D99B5C]`
  - **accent-amber-soft**: `text-[#E8C098]` or `bg-[#E8C098]`
  - **accent-terracotta-pale**: `text-[#D9B3A8]` or `bg-[#D9B3A8]`

### Data Visualization Charts
For data visualization charts only.
  - Standard data colors: `#E8E5E3`, `#C9C3BE`, `#A8A09A`, `#867D77`, `#6B635E`, `#4D4642`
  - Important data can use small amounts of: `#D99B5C`, `#C4756B`, `#9FB89A`, `#7A8FA3`

## Typography
- **Font Stack**:
  - **font-family-base**: `-apple-system, BlinkMacSystemFont, "Segoe UI"` — For regular UI copy

- **Font Size & Weight**:
  - **Caption**: `text-base font-normal`
  - **Body**: `text-lg font-normal`
  - **Body Emphasized**: `text-lg font-semibold`
  - **Card Title / Subtitle**: `text-xl font-semibold`
  - **Page Title**: `text-2xl font-semibold`
  - **Headline**: `text-4xl font-semibold`

- **Line Height**: 1.5

## Border Radius
  - **Small**: 8px — Elements inside cards (e.g., photos)
  - **Medium**: 12px
  - **Large**: 16px — Cards
  - **Full**: full — Toggles, avatars, small tags, inputs, etc.

## Layout & Spacing
  - **Tight**: 12px - For closely related small internal elements, such as icons and text within buttons
  - **Compact**: 16px - For small gaps between small containers, such as a line of tags
  - **Standard**: 24px - For gaps between medium containers like list items
  - **Relaxed**: 32px - For gaps between large containers and sections
  - **Section**: 40px - For major section divisions

## Create Boundaries (contrast of surface color, borders, shadows)
Case: No borders, dividers, or shadows. Primarily relying on subtle surface color differences with minimal contrast to create unified, layered minimalism.

### Borders
  - **Case 1**: No Borders.

### Dividers
  - **Case 1**: No dividers.

### Shadows & Effects
  - **Case 1**: No shadow.

## Visual Emphasis for Containers
When containers (tags, cards, list items, rows) need visual emphasis to indicate priority, status, or category, use the following techniques:

| Technique | Implementation Notes | Best For | Avoid |
|-----------|---------------------|----------|-------|
| Background Tint | Slightly darker/lighter color or reduce transparency of backgrounds | Gentle, common approach for moderate emphasis needs | Heavy colors on large areas (e.g., red background for entire large cards) |
| Status Tag/Label | Add colored tag/label inside container | Larger containers | - |

## Assets
### Image

- For normal `<img>`: `object-cover`
- For `<img>` with:
  - Slight overlay: `object-cover brightness-85`
  - Heavy overlay: `object-cover brightness-50`

### Icon

- Use Lucide icons from Iconify.
- To ensure an aesthetic layout, each icon should be centered in a square container, typically without a background, matching the icon's size.
- Use Tailwind font size to control icon size
- Example:
  ```html
  <div class="flex items-center justify-center bg-transparent w-5 h-5">
  <iconify-icon icon="lucide:utensils" class="text-base"></iconify-icon>
  </div>
  ```

### Third-Party Brand Logos:
   - Use Brand Icons from Iconify.
   - Logo Example:
     Monochrome Logo: `<iconify-icon icon="simple-icons:x"></iconify-icon>`
     Colored Logo: `<iconify-icon icon="logos:google-icon"></iconify-icon>`

### User's Own Logo:
- To protect copyright, do **NOT** use real product logos as a logo for a new product, individual user, or other company products.
- **Icon-based**:
  - **Graphic**: Use a simple, relevant icon (e.g., a `utensils` icon for restaurant, a `qr-code` icon for QR operations).

## Page Layout - Web (*EXTREMELY* important)
### Determine Layout Type
- Choose between Vertical or Horizontal layout based on whether the primary navigation is a full-width top header or a full-height sidebar (left/right).
- User requirements typically indicate the layout preference. If unclear, consider:
  - Marketing/content sites typically use Vertical Layout.
  - Functional/dashboard sites can use either, depending on visual style. Sidebars accommodate more complex navigation than top bars. For complex navigation needs with a preference for minimal chrome (Vertical Layout adds an extra fixed header), choose Horizontal Layout (omits the fixed top header).
- Vertical Layout Diagram:
┌──────────────────────────────────────────────────────┐
│  Header (Primary Nav)                                │
├──────────┬──────────────────────────────┬────────────┤
│Left      │ Sub-header (Tertiary Nav)    │ Right      │
│Sidebar   │ (optional)                   │ Sidebar    │
│(Secondary├──────────────────────────────┤ (Utility   │
│Nav)      │ Main Content                 │ Panel)     │
│(optional)│                              │ (optional) │
│          │                              │            │
└──────────┴──────────────────────────────┴────────────┘
- Horizontal Layout Diagram:
┌──────────┬──────────────────────────────┬───────────┐
│          │ Header (Secondary Nav)       │           │
│ Left     │ (optional)                   │ Right     │
│ Sidebar  ├──────────────────────────────┤ Sidebar   │
│ (Primary │ Main Content                 │ (Utility  │
│ Nav)     │                              │ Panel)    │
│          │                              │ (optional)│
│          │                              │           │
└──────────┴──────────────────────────────┴───────────┘
### Detailed Layout Code
**Vertical Layout**
```html
<!-- Body: Adjust width (w-[1440px]) based on target screen size -->
<body class="w-[1440px] min-h-[700px] font-[-apple-system,BlinkMacSystemFont,'Segoe UI'] leading-[1.5]">

  <!-- Header (Primary Nav): Fixed height -->
  <header class="w-full">
    <!-- Header content -->
  </header>

  <!-- Content Container: Must include 'flex' class -->
  <div class="w-full flex min-h-[700px]">
    <!-- Left Sidebar (Secondary Nav) (Optional): Remove if not needed. If Left Sidebar exists, use its ml to control left page margin -->
    <aside class="flex-shrink-0 min-w-fit">

    </aside>

    <!-- Main Content Area:
     Use Main Content Area's horizontal padding (px) to control distance from main content to sidebars or page edges.
     For pages without sidebars (like Marketing Pages, simple content pages such as help centers, privacy policies) use larger values (px-30 to px-80), for pages with sidebars (Functional/Dashboard Pages, complex content pages with multi-level navigation like knowledge base articles) use moderate values (px-8 to px-16) -->
    <main class="flex-1 overflow-x-hidden flex flex-col">
    <!--  Main Content -->

    </main>

    <!-- Right Sidebar (Utility Panel) (Optional): Remove if not needed. If Right Sidebar exists, use its mr to control right page margin -->
    <aside class="flex-shrink-0 min-w-fit">
    </aside>

  </div>
</body>
```

**Horizontal Layout**

```html
<!-- Body: Adjust width (w-[1440px]) based on target screen size. Must include 'flex' class -->
<body class="w-[1440px] min-h-[700px] flex font-[-apple-system,BlinkMacSystemFont,'Segoe UI'] leading-[1.5]">

<!-- Left Sidebar (Primary Nav): Use its ml to control left page margin -->
  <aside class="flex-shrink-0 min-w-fit">
  </aside>

  <!-- Content Container-->
  <div class="flex-1 overflow-x-hidden flex flex-col min-h-[700px]">

    <!-- Header (Secondary Nav) (Optional): Remove if not needed. If Header exists, use its mx to control distance to left/right sidebars or page margins -->
    <header class="w-full">
    </header>

    <!-- Main Content Area: Use Main Content Area's pl to control distance from main content to left sidebar. Use pr to control distance to right sidebar/right page edge -->
    <main class="w-full">
    </main>


  </div>

  <!-- Right Sidebar (Utility Panel) (Optional): Remove if not needed. If Right Sidebar exists, use its mr to control right page margin -->
  <aside class="flex-shrink-0 min-w-fit">
  </aside>

</body>
```

## Tailwind Component Examples (Key attributes)
**Important Note**: Use utility classes directly. Do NOT create custom CSS classes or add styles in <style> tags for the following components

### Basic

- **Button**: (Note: Use flex and items-center for the container)
  - Example 1 (text button):
    - button: `flex items-center`
      - span(button copy): `whitespace-nowrap`
  - Example 2 (icon button):
    - button: `flex items-center`
      - icon

- **Tag Group (Filter Tags)** (Note: `overflow-x-auto` and `whitespace-nowrap` are required)
  - container(scrollable): `flex overflow-x-auto [&::-webkit-scrollbar]:hidden`
    - label (Tag item 1):
      - input: `type="radio" name="tag1" class="sr-only peer" checked`
      - div: `bg-[] text-[] peer-checked:bg-[] peer-checked:text-[] hover:opacity-70 transition whitespace-nowrap`

### Data Entry
- **Progress bars/Slider**: `h-3`
- **Checkbox**
  - label:
    - input: `type="checkbox" class="sr-only peer"`
    - div: `bg-[#C4756B]/8 rounded-md flex items-center justify-center peer-checked:bg-[#C4756B] text-transparent peer-checked:text-white/85`
      - svg(Checkmark): `stroke="currentColor" stroke-width="4"`
    - span(text)
- **Radio button**
  - label:
    - input: `type="radio" name="option1" class="sr-only peer"`
    - div: `bg-[#C4756B]/8 rounded-full flex items-center justify-center peer-checked:bg-[#C4756B] text-transparent peer-checked:text-white/85`
      - svg(dot indicator): `fill="currentColor"`
    - span(text)
- **Switch/Toggle**
  - label:
    - div: `relative`
      - input: `type="checkbox" class="sr-only peer"`
      - div(Toggle track): `w-14 h-7 bg-[#C4756B]/8 peer-checked:bg-[#C4756B] transition`
      - div(Toggle thumb): `absolute top-1 left-1 w-5 h-5 bg-white rounded-full peer-checked:translate-x-7 transition`
    - span(text)

- **Select/Dropdown**
  - Select container: `flex items-center`
    - text
    - Dropdown icon(square container): `flex items-center justify-center bg-transparent`
      - icon

### Container
- **Navigation Menu - horizontal**
    - Navigation with sections/grouping:
        - Nav Container: `flex items-center justify-between w-full`
        - Left Section: `flex items-center gap-10`
          - Menu Item: `flex items-center gap-3`
        - Right Section: `flex items-center gap-4`
          - Menu Item: `flex items-center gap-3`
          - Notification (if applicable): `relative flex items-center justify-center w-12 h-12`
            - notification-icon: `w-6 h-6`
            - badge (if has unread): `absolute -top-1 -right-1 w-6 h-6 rounded-full flex items-center justify-center`
              - badge-count:
          - Avatar(if applicable): `flex items-center`
            - avatar-image: `w-10 h-10 rounded-full`
            - dropdown-icon (if applicable): `w-6 h-6`

- **Card**
    - Example 1 (Vertical card with image and text):
        - Card: `bg-white rounded-2xl flex flex-col p-4 gap-4`
        - Image: `rounded-lg w-full`
        - Text area: `flex flex-col gap-3`
          - card-title: `text-base font-semibold`
          - card-subtitle: `text-xs font-normal`
    - Example 2 (Horizontal card with image and text):
        - Card: `bg-white rounded-2xl flex gap-4`
        - Image: `rounded-lg h-full`
        - Text area: `flex flex-col gap-4`
          - card-title: `text-base font-semibold`
          - card-subtitle: `text-xs font-normal`
    - Example 3 (Image-focused card: no background or padding. Avoid rounded corners on container as they cause only top corners of image to be rounded):
        - Card: `flex flex-col gap-4` (no rounded corners)
        - Image: `rounded-2xl w-full`
        - Text area: `flex flex-col gap-3`
          - card-title: `text-base font-semibold`
          - card-subtitle: `text-xs font-normal`
    - Example 4 (text-only cards, simple cards, such as Upgrade Card, Activity Summary Cards):
        - Card: `bg-white rounded-2xl flex`

## Additional Notes
This style guide prioritizes generous whitespace and minimal visual separation to maintain a calm, refined aesthetic appropriate for restaurant management interfaces. The warm terracotta palette brings approachability while maintaining professional clarity for operational tasks like table management and QR code operations.

<colors_extraction>
#C4756B
#D99088
#A85D54
#F5F1EF
#FAF7F5
#FCFAF9
#FFFFFF
#C4756B14
#A85D541F
#000000D9
#000000A6
#00000073
#00000047
#FFFFFFD9
#FFFFFF99
#9FB89A
#D8E5D6
#D4958A
#F5DDD9
#E8C89A
#F7EBDB
#7A8FA3
#D4DFE8
#D99B5C
#E8C098
#D9B3A8
#E8E5E3
#C9C3BE
#A8A09A
#867D77
#6B635E
#4D4642
</colors_extraction>
