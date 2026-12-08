<script setup lang="ts">
import { PhPencilSimple, PhTrash } from '@phosphor-icons/vue'

defineEmits<{
  deleteCategory: []
  edit: []
}>()
</script>

<template>
  <div class="flex justify-end gap-2">
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-surface-muted hover:text-fg focus:outline-none focus:ring-2 focus:ring-accent"
      aria-label="Edit category"
      title="Edit category"
      @click="$emit('edit')"
    >
      <PhPencilSimple :size="18" weight="bold" aria-hidden="true" />
    </button>
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-danger-soft hover:text-danger-fg focus:outline-none focus:ring-2 focus:ring-danger"
      aria-label="Delete category"
      title="Delete category"
      @click="$emit('deleteCategory')"
    >
      <PhTrash :size="18" weight="bold" aria-hidden="true" />
    </button>
  </div>
</template>
