# Dark mode

> **Status:** implemented. This document describes the shipped behavior and the trade-offs behind it.

Dark mode lets users switch the client between a light and a dark theme, or follow their operating system's setting. The change is client-only; the API is not involved.

## Goals and scope

- A three-state preference: **Light**, **Dark**, and **System**. The default is **System**.
- Coverage of every view and shared component in `client/src`.
- No flash of the wrong theme when the page loads.
- Native controls (date picker, `<select>` popups, scrollbars, autofill) follow the active theme.
- Text meets WCAG AA contrast in both themes (4.5:1 for body text, 3:1 for large text and UI boundaries).

Out of scope: per-user server persistence, custom accent colors, and a high-contrast theme.

## Starting point

Before dark mode, the client used Vue 3, Vite, and Tailwind CSS v4 (`@tailwindcss/vite`), with no component library and no chart library. Colors were hardcoded Tailwind palette utilities written directly in templates:

| Group | Classes in use (most frequent first) |
| --- | --- |
| Neutrals | `bg-white`, `text-stone-700`, `bg-stone-100`, `text-stone-950`, `border-stone-200`, `text-stone-600`, `text-stone-500`, `border-stone-300`, `bg-stone-50`, `divide-stone-200`, `bg-stone-950/40` |
| Accent | `ring-emerald-500`, `border-emerald-500`, `ring-emerald-500/20`, `bg-emerald-600`/`700`, `bg-emerald-50`/`100`, `text-emerald-700` |
| Danger | `text-rose-700`, `bg-rose-50`, `ring-rose-500`, `border-rose-200`, `bg-rose-600`/`700` |
| One-off status | `sky-*` and `amber-*`, only in `views/imports/components/ImportStatusCell.vue` |

That is about 45 distinct color classes across about 35 files. The largest consumers are `components/inputs/MultiSelectInput.vue` and `components/tables/DataTable.vue`. No file used the `dark:` variant.

Colors also appeared outside templates:

- `client/src/style.css` set `:root { color: #1c1917; background: #fafaf9; }`.
- Some page controllers pass class strings to table cells, for example `text-stone-950` and `text-stone-800` in `views/dashboard/useController.ts`, and the same pattern in `views/transactions/useController.ts` and `views/person/useController.ts`.

## Technical decisions

### D1. Color strategy: semantic tokens backed by CSS variables

**Decision.** Role-based colors are Tailwind theme variables in `client/src/style.css`, with their values overridden under `.dark`. Components use role names such as `bg-surface`, `text-fg-muted`, and `border-line`, and never refer to the theme.

```css
@import "tailwindcss";

@custom-variant dark (&:where(.dark, .dark *));

@theme {
  --color-canvas: var(--color-stone-50);
  --color-surface: var(--color-white);
  --color-surface-muted: var(--color-stone-100);
  --color-fg: var(--color-stone-950);
  --color-fg-muted: var(--color-stone-700);
  --color-fg-subtle: var(--color-stone-500);
  --color-line: var(--color-stone-200);
  --color-line-strong: var(--color-stone-300);
  --color-accent: var(--color-emerald-600);
  --color-accent-hover: var(--color-emerald-700);
  --color-accent-soft: var(--color-emerald-50);
  --color-accent-fg: var(--color-emerald-700);
  --color-danger: var(--color-rose-600);
  --color-danger-hover: var(--color-rose-700);
  --color-danger-soft: var(--color-rose-50);
  --color-danger-fg: var(--color-rose-700);
  --color-danger-line: var(--color-rose-200);
  --color-on-accent: var(--color-white);
  /* plus accent-line and the neutral-fill tokens, see D8 */
  --color-overlay: color-mix(in oklab, var(--color-stone-950) 40%, transparent);
}

.dark {
  --color-canvas: var(--color-stone-950);
  --color-surface: var(--color-stone-900);
  /* ...the rest of the dark values, see D8 */
}
```

Use plain `@theme`, **not** `@theme inline`. With `inline`, Tailwind writes the resolved value into every utility, so overriding the variable under `.dark` has no effect. Opacity modifiers such as `ring-accent/20` still work, because Tailwind v4 builds them with `color-mix()`.

**Alternatives considered.**

| Option | Pros | Cons |
| --- | --- | --- |
| **Semantic tokens (chosen)** | Theme logic lives in one file. New components get dark mode for free. The palette is tuned in one place. | A one-time migration of every color class. The team must learn a small token vocabulary. |
| `dark:` variant on every class | No setup. The Tailwind docs use it as the default example. | Roughly doubles the color classes (about 45 kinds across about 35 files). Every new component must remember the dark pair, which is easy to forget and hard to review. |
| Redefine `--color-stone-*` under `.dark` (invert the scale) | Zero component edits. | `stone-50` would mean "dark", which misleads readers. It cannot handle `white`: `bg-white` is a surface and should invert, while `text-white` on buttons must not. |

**Rule for one-off colors.** A color used by only one component may stay as palette classes with `dark:` variants. Current cases:

- The `sky` and `amber` status pills in `views/imports/components/ImportStatusCell.vue` (the Finished and Failed pills use the accent and danger tokens).
- The live/connecting dot in `views/imports/components/ImportActions.vue` (`bg-emerald-500` / `bg-amber-500`), which reads well on both themes without a dark variant.

Once a color is used in two or more components, it becomes a token.

### D2. Dark selector: a `.dark` class on `<html>`

**Decision.** A `dark` class is toggled on `document.documentElement`. The `@custom-variant` line in D1 makes the `dark:` variant follow that class instead of the media query.

**Trade-off.** Relying on `@media (prefers-color-scheme: dark)` alone needs no JavaScript, but users could not choose a theme that differs from their OS. The class strategy needs a small script (D5) but supports the manual toggle.

### D3. Preference store: `client/src/stores/theme.ts`

**Decision.** `useTheme()` follows the module-level store pattern of `client/src/stores/toast.ts`. It returns:

- `mode`: a read-only `ref<ThemeMode>` (`'light' | 'dark' | 'system'`), read from storage at module load.
- `resolvedTheme`: a computed `'light' | 'dark'`. When `mode` is `system`, it follows `matchMedia('(prefers-color-scheme: dark)')`.
- `setTheme(mode)`: updates the ref and persists it.

At module level, a `watchEffect` applies `resolvedTheme` to `<html>` (the `dark` class plus `style.colorScheme`), and a `matchMedia` `change` listener keeps System mode in step with live OS changes. The store is loaded by `ThemeToggle.vue`, which is always mounted in the header.

**Trade-off.** Pinia, or VueUse's `useColorMode`, would provide the same behavior, but each adds a dependency for about 40 lines of code. The repo already uses plain module stores, so this keeps one pattern.

### D4. Persistence: `localStorage` key `fm-theme`

**Decision.** The mode string is stored in `localStorage` under `fm-theme`. Reads and writes are wrapped in `try`/`catch`, because storage can throw (for example in some private-browsing modes or when blocked by policy). The store falls back to `system` on failure or on an unknown value. If writing fails, the choice lasts until the page is reloaded.

**Trade-off.** The preference is per browser and does not sync across devices. A server-side preference would sync, but the API has no user or authentication model to attach it to. `localStorage` is also synchronous, which the pre-paint script in D5 depends on. Revisit this if accounts are added.

### D5. No flash of the wrong theme: an inline script in `client/index.html`

**Decision.** A small blocking script in `<head>` applies the theme before first paint:

```html
<script>
  // Keep in sync with resolve logic in src/stores/theme.ts
  (function () {
    var mode = 'system'
    try { mode = localStorage.getItem('fm-theme') || 'system' } catch (e) {}
    var dark = mode === 'dark' ||
      (mode !== 'light' && matchMedia('(prefers-color-scheme: dark)').matches)
    document.documentElement.classList.toggle('dark', dark)
    document.documentElement.style.colorScheme = dark ? 'dark' : 'light'
  })()
</script>
```

`useTheme()` takes over once the app mounts.

**Trade-off.** The script duplicates about five lines of resolution logic from the store, and the two must stay in sync (hence the comment). Applying the class from `main.ts` instead would keep the logic in one place, but the bundle loads after first paint, so every dark-mode load would flash white.

### D6. Native controls: the CSS `color-scheme` property

**Decision.** `style.css` declares `:root { color-scheme: light; }` and `:root.dark { color-scheme: dark; }` (the extra `:root` keeps the dark rule from losing to the light one on specificity), alongside the inline style set by D5. The browser then themes the date picker in `components/inputs/DateInput.vue`, the `<select>` popup in `components/inputs/SelectInput.vue`, scrollbars, and autofill.

**Trade-off.** None worth noting. Restyling those controls by hand is inconsistent across browsers, and some parts (the date picker popup) cannot be styled at all.

### D7. Toggle UI: a three-option control in the app header

**Decision.** `client/src/components/buttons/ThemeToggle.vue` is a segmented control with Light, Dark, and System options, placed in the header in `client/src/App.vue` next to the main navigation. It uses `PhSun`, `PhMoon`, and `PhDesktop` from `@phosphor-icons/vue`.

It is a `role="radiogroup"` labelled "Theme". Each option is a `role="radio"` button with `aria-checked`, an `aria-label`, and a matching tooltip. Only the selected option is in the tab order (roving `tabindex`); arrow keys move the selection, and every option shows the accent focus ring.

The control is shared across every page, so it lives in `client/src/components/`, per the [client view and component pattern](../client/view-component-pattern.md).

**Trade-off.** A two-state sun/moon button is simpler and takes less space, but once the user clicks it there is no way back to following the OS. The three-state control keeps that option visible.

### D8. Dark palette

**Decision.** Dark values come from the same Tailwind scales, so the brand stays recognizable:

| Token | Light | Dark |
| --- | --- | --- |
| `canvas` | `stone-50` | `stone-950` |
| `surface` | `white` | `stone-900` |
| `surface-muted` | `stone-100` | `stone-800` |
| `fg` | `stone-950` | `stone-50` |
| `fg-muted` | `stone-700` | `stone-300` |
| `fg-subtle` | `stone-500` | `stone-400` |
| `line` | `stone-200` | `stone-800` |
| `line-strong` | `stone-300` | `stone-700` |
| `accent` | `emerald-600` | `emerald-500` |
| `accent-hover` | `emerald-700` | `emerald-400` |
| `accent-soft` | `emerald-50` | `emerald-950` |
| `accent-fg` | `emerald-700` | `emerald-300` |
| `accent-line` | `emerald-200` | `emerald-900` |
| `danger` | `rose-600` | `rose-500` |
| `danger-hover` | `rose-700` | `rose-400` |
| `danger-soft` | `rose-50` | `rose-950` |
| `danger-fg` | `rose-700` | `rose-300` |
| `danger-line` | `rose-200` | `rose-900` |
| `on-accent` | `white` | `stone-950` |
| `neutral-fill` | `stone-600` | `stone-700` |
| `neutral-fill-hover` | `stone-700` | `stone-600` |
| `on-neutral-fill` | `white` | `white` |
| `overlay` | `stone-950` at 40% | `black` at 60% |

On dark backgrounds, accent and danger colors move one or two steps lighter to keep their contrast. Surfaces get lighter as they rise (canvas, then surface, then surface-muted), because dark themes show elevation with lightness instead of shadows.

`on-accent` is the text color on both accent and danger filled buttons. In dark mode it is `stone-950`, because white on `emerald-500` is only 2.5:1; `stone-950` reaches 8.0:1 on `emerald-500` and 5.3:1 on `rose-500`.

Measured dark contrast (WCAG): `fg` on `surface` 16.8:1, `fg-muted` on `surface` 11.8:1, `fg-subtle` on `surface-muted` 5.9:1, `accent-fg` on `accent-soft` 10.0:1, `danger-fg` on `danger-soft` 8.2:1, white on `neutral-fill` 10.3:1.

## Class migration map

| Current class | Token class |
| --- | --- |
| `bg-stone-50` | `bg-canvas` |
| `bg-white` (surfaces) | `bg-surface` |
| `bg-stone-100` | `bg-surface-muted` |
| `text-stone-950`, `text-stone-900`, `text-stone-800` | `text-fg` |
| `text-stone-700`, `text-stone-600` | `text-fg-muted` |
| `text-stone-500`, `text-stone-400` | `text-fg-subtle` |
| `border-stone-200`, `divide-stone-200`, `divide-stone-100` | `border-line`, `divide-line` |
| `border-stone-300` | `border-line-strong` |
| `bg-emerald-600` / `hover:bg-emerald-700` | `bg-accent` / `hover:bg-accent-hover` |
| `bg-emerald-50`, `bg-emerald-100` | `bg-accent-soft` |
| `text-emerald-700`, `text-emerald-600` | `text-accent-fg` |
| `ring-emerald-500`, `border-emerald-500`, `ring-emerald-500/20` | `ring-accent`, `border-accent`, `ring-accent/20` |
| `text-white` on accent and danger filled buttons | `text-on-accent` |
| `bg-rose-600` / `hover:bg-rose-700` | `bg-danger` / `hover:bg-danger-hover` |
| `bg-rose-50`, `text-rose-700`, `border-rose-200`, `ring-rose-500` | `bg-danger-soft`, `text-danger-fg`, `border-danger-line`, `ring-danger` |
| `border-emerald-200` (success toast) | `border-accent-line` |
| `bg-stone-950/40` (modal backdrop) | `bg-overlay` |
| `bg-stone-600` / `hover:bg-stone-700` / `focus:ring-stone-500` / `text-white` (`FilledButton` `color="stone"`) | `bg-neutral-fill` / `hover:bg-neutral-fill-hover` / `focus:ring-neutral-fill` / `text-on-neutral-fill` |

The map merges a few nearby shades into one token, so some light-mode elements moved by one step when they were migrated: `text-stone-600` became `stone-700`, `text-stone-800`/`900` became `stone-950`, `text-stone-400` became `stone-500`, `divide-stone-100` became `stone-200`, `bg-emerald-100` became `emerald-50`, and `text-emerald-600` became `emerald-700`. This was accepted to keep the token vocabulary small.

## Implementation steps

The work followed these steps. Apart from the shade merges listed under the migration map, light mode looked the same after every step.

1. **Foundation.** In `style.css`, add the tokens with light values equal to today's colors, the `.dark` overrides, the `@custom-variant`, and `color-scheme`. Replace the hex values in `:root` with `var(--color-fg)` and `var(--color-canvas)`.
2. **Store and pre-paint script.** Add `client/src/stores/theme.ts` (D3, D4) and the inline script in `client/index.html` (D5).
3. **Toggle.** Add the theme control component and place it in the `App.vue` header (D7).
4. **Shared components.** Migrate `client/src/components/**`, starting with the largest consumers (`MultiSelectInput.vue`, `DataTable.vue`), then the other inputs, dialogs, `FilledButton.vue`, `HostToast.vue`, and `ErrorAlert.vue`.
5. **Views and controllers.** Migrate `App.vue`, `views/**/components/*.vue`, and the class strings in `views/*/useController.ts`.
6. **One-off colors.** Add `dark:` variants to `ImportStatusCell.vue`.
7. **Clean-up check.** Run the command below. It should list nothing except documented exceptions (today, only the connection dot in `ImportActions.vue`):

   ```sh
   grep -rnE '\b(bg|text|border|ring|divide)-(white|stone|emerald|rose)\b' client/src
   ```

8. **Conventions.** The [client view and component pattern](../client/view-component-pattern.md) has a *Color tokens* section: use semantic color tokens, not raw palette classes.

## Risks

- **Missed classes.** Class strings in `.ts` files and inside dynamic `:class` bindings are easy to overlook. The grep in step 7 covers both, because it searches every file in `client/src`.
- **Contrast regressions.** Muted and subtle text on dark surfaces is the most likely place to fail AA. Check it with the DevTools contrast checker.
- **Known contrast gaps (not fixed).** Two gaps predate dark mode and were left alone so that light mode keeps its current look:
  - White text on `emerald-600` (light `accent` buttons) is 3.7:1, below 4.5:1 for small text.
  - Input borders (`line-strong`) are below the 3:1 UI-boundary target in both themes (`stone-300` on white, `stone-700` on `stone-900`).
- **Script and store drift.** The resolution logic exists twice (D5). Keep the storage key and the fallback value identical, and keep the comment that links the two.
- **Future third-party UI.** Any library added later must be configured to read the tokens, or it will ignore the theme.

## Verification

- Run `pnpm type-check` and `pnpm build` in `client/`.
- After step 1, compare every page against the current build. Light mode must be visually unchanged.
- With `pnpm dev`, open Dashboard, Transactions, Imports, Auto assign, Person, and Categories in both themes. Open every dialog, toast, multi-select panel, date picker, and select.
- Set the mode to System, then use DevTools → Rendering → *Emulate CSS media feature prefers-color-scheme*. The theme must switch live, without a reload.
- Choose Dark and hard-reload. There must be no white flash.
- Block site storage in the browser and reload. The app must fall back to System without errors.
- Run the grep from step 7.
