<script setup lang="ts">
withDefaults(
  defineProps<{
    disabled?: boolean
    hideLabel?: boolean
    label: string
    max?: number
    min?: number
    required?: boolean
    step?: number | 'any'
  }>(),
  {
    disabled: false,
    hideLabel: false,
    max: undefined,
    min: undefined,
    required: false,
    step: 'any',
  },
)

// The model stays a string, like the other inputs, so an empty field is ''.
const model = defineModel<string>({ required: true })
</script>

<template>
  <label class="block">
    <span :class="hideLabel ? 'sr-only' : 'text-sm font-medium text-fg-muted'">{{ label }}</span>
    <input
      v-model="model"
      class="w-full rounded-md border border-line-strong px-3 py-2 text-sm focus:border-accent focus:outline-none focus:ring-2 focus:ring-accent/20 disabled:cursor-not-allowed disabled:bg-surface-muted"
      :class="{ 'mt-1': !hideLabel }"
      type="number"
      inputmode="decimal"
      :disabled="disabled"
      :max="max"
      :min="min"
      :required="required"
      :step="step"
    />
  </label>
</template>
