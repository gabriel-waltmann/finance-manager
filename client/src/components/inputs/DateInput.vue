<script setup lang="ts">
withDefaults(
  defineProps<{
    disabled?: boolean
    label: string
    required?: boolean
  }>(),
  {
    disabled: false,
    required: false,
  },
)

const model = defineModel<string>({ required: true })

defineEmits<{
  change: []
}>()
</script>

<template>
  <label class="block">
    <span class="text-sm font-medium text-fg-muted">{{ label }}</span>
    <input
      v-model="model"
      class="mt-1 w-full rounded-md border border-line-strong px-3 py-2 text-sm focus:border-accent focus:outline-none focus:ring-2 focus:ring-accent/20 disabled:cursor-not-allowed disabled:bg-surface-muted"
      type="date"
      :disabled="disabled"
      :required="required"
      @change="$emit('change')"
    />
  </label>
</template>
