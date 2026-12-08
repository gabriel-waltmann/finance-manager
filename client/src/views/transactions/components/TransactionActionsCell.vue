<script setup lang="ts">
import { PhPencilSimple, PhTrash } from '@phosphor-icons/vue'

defineEmits<{
  deleteTransaction: []
  edit: []
}>()
</script>

<template>
  <div class="flex justify-end gap-2">
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-surface-muted hover:text-fg focus:outline-none focus:ring-2 focus:ring-accent"
      aria-label="Edit transaction"
      title="Edit transaction"
      @click="$emit('edit')"
    >
      <PhPencilSimple :size="18" weight="bold" aria-hidden="true" />
    </button>
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-danger-soft hover:text-danger-fg focus:outline-none focus:ring-2 focus:ring-danger"
      aria-label="Delete transaction"
      title="Delete transaction"
      @click="$emit('deleteTransaction')"
    >
      <PhTrash :size="18" weight="bold" aria-hidden="true" />
    </button>
  </div>
</template>
