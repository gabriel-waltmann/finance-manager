<script setup lang="ts">
import { PhDesktop, PhMoon, PhSun } from '@phosphor-icons/vue'
import { nextTick, ref } from 'vue'
import { useTheme, type ThemeMode } from '@/stores/theme'

const { mode, setTheme } = useTheme()

const options = [
  { value: 'light', label: 'Light theme', icon: PhSun },
  { value: 'dark', label: 'Dark theme', icon: PhMoon },
  { value: 'system', label: 'Follow system theme', icon: PhDesktop },
] as const satisfies readonly { value: ThemeMode, label: string, icon: unknown }[]

const buttons = ref<HTMLButtonElement[]>([])

async function select(index: number) {
  const option = options[(index + options.length) % options.length]
  if (!option) return
  setTheme(option.value)
  await nextTick()
  buttons.value.find((button) => button.dataset.value === option.value)?.focus()
}

function handleKeydown(event: KeyboardEvent, index: number) {
  if (event.key === 'ArrowRight' || event.key === 'ArrowDown') {
    event.preventDefault()
    void select(index + 1)
  } else if (event.key === 'ArrowLeft' || event.key === 'ArrowUp') {
    event.preventDefault()
    void select(index - 1)
  }
}
</script>

<template>
  <div
    class="inline-flex shrink-0 items-center gap-0.5 rounded-lg border border-line bg-surface-muted p-0.5"
    role="radiogroup"
    aria-label="Theme"
  >
    <button
      v-for="(option, index) in options"
      :key="option.value"
      ref="buttons"
      type="button"
      role="radio"
      :data-value="option.value"
      :aria-checked="mode === option.value"
      :aria-label="option.label"
      :title="option.label"
      :tabindex="mode === option.value ? 0 : -1"
      class="flex size-8 items-center justify-center rounded-md focus:outline-none focus:ring-2 focus:ring-accent"
      :class="mode === option.value
        ? 'bg-surface text-fg shadow-sm'
        : 'text-fg-subtle hover:text-fg'"
      @click="select(index)"
      @keydown="handleKeydown($event, index)"
    >
      <component :is="option.icon" :size="18" :weight="mode === option.value ? 'fill' : 'regular'" aria-hidden="true" />
    </button>
  </div>
</template>
