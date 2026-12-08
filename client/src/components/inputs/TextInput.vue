<script setup lang="ts">
withDefaults(
  defineProps<{
    disabled?: boolean
    label: string
    maxLength?: number
    placeholder?: string
    required?: boolean
    type?: 'email' | 'search' | 'tel' | 'text'
  }>(),
  {
    disabled: false,
    placeholder: undefined,
    maxLength: undefined,
    required: false,
    type: 'text',
  },
)

const model = defineModel<string>({ required: true })
</script>

<template>
  <label class="block">
    <span class="text-sm font-medium text-fg-muted">{{ label }}</span>
    <input
      v-model="model"
      class="mt-1 w-full rounded-md border border-line-strong px-3 py-2 text-sm focus:border-accent focus:outline-none focus:ring-2 focus:ring-accent/20"
      :type="type"
      :disabled="disabled"
      :maxlength="maxLength"
      :placeholder="placeholder"
      :required="required"
    />
  </label>
</template>
