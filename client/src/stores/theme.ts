import { computed, readonly, ref, watchEffect } from 'vue'

export type ThemeMode = 'light' | 'dark' | 'system'
export type ResolvedTheme = 'light' | 'dark'

// Keep the key and fallback in sync with the pre-paint script in index.html.
const STORAGE_KEY = 'fm-theme'
const THEME_MODES: readonly ThemeMode[] = ['light', 'dark', 'system']

function isThemeMode(value: unknown): value is ThemeMode {
  return THEME_MODES.includes(value as ThemeMode)
}

function readStoredMode(): ThemeMode {
  try {
    const stored = localStorage.getItem(STORAGE_KEY)
    return isThemeMode(stored) ? stored : 'system'
  } catch {
    return 'system'
  }
}

function writeStoredMode(value: ThemeMode) {
  try {
    localStorage.setItem(STORAGE_KEY, value)
  } catch {
    // Storage can be blocked (private browsing, site policy). The choice then lasts for this page only.
  }
}

const systemQuery = window.matchMedia('(prefers-color-scheme: dark)')
const systemDark = ref(systemQuery.matches)
systemQuery.addEventListener('change', (event) => {
  systemDark.value = event.matches
})

const mode = ref<ThemeMode>(readStoredMode())

const resolvedTheme = computed<ResolvedTheme>(() => {
  if (mode.value === 'system') return systemDark.value ? 'dark' : 'light'
  return mode.value
})

watchEffect(() => {
  const dark = resolvedTheme.value === 'dark'
  document.documentElement.classList.toggle('dark', dark)
  document.documentElement.style.colorScheme = dark ? 'dark' : 'light'
})

function setTheme(value: ThemeMode) {
  mode.value = value
  writeStoredMode(value)
}

export function useTheme() {
  return {
    mode: readonly(mode),
    resolvedTheme,
    setTheme,
  }
}
