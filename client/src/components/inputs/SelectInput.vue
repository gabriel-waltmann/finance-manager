<script setup lang="ts">
interface SelectOption {
  label: string
  value: string
}

defineProps<{
  disabled?: boolean
  hideLabel?: boolean
  label: string
  options: SelectOption[]
  required?: boolean
}>()

const model = defineModel<string>({ required: true })

defineEmits<{
  change: [event: Event]
}>()
</script>

<template>
  <label class="block">
    <span :class="hideLabel ? 'sr-only' : 'text-sm font-medium text-fg-muted'">{{ label }}</span>
    <select
      v-model="model"
      class="w-full rounded-md border border-line-strong bg-surface px-3 py-2 text-sm text-fg-muted focus:border-accent focus:outline-none focus:ring-2 focus:ring-accent/20 disabled:cursor-not-allowed disabled:bg-surface-muted"
      :class="{ 'mt-1': !hideLabel }"
      :disabled="disabled"
      :required="required"
      @change="$emit('change', $event)"
    >
      <option v-for="option in options" :key="option.value" :value="option.value">
        {{ option.label }}
      </option>
    </select>
  </label>
</template>
