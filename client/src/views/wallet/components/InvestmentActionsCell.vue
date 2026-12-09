<script setup lang="ts">
import { PhPencilSimple, PhPlusCircle, PhTrash } from '@phosphor-icons/vue'

defineEmits<{
  deleteInvestment: []
  edit: []
  recordPosition: []
}>()
</script>

<template>
  <div class="flex justify-end gap-2">
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-surface-muted hover:text-fg focus:outline-none focus:ring-2 focus:ring-accent"
      aria-label="Record balance"
      title="Record balance"
      @click="$emit('recordPosition')"
    >
      <PhPlusCircle :size="18" weight="bold" aria-hidden="true" />
    </button>
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-surface-muted hover:text-fg focus:outline-none focus:ring-2 focus:ring-accent"
      aria-label="Edit investment"
      title="Edit investment"
      @click="$emit('edit')"
    >
      <PhPencilSimple :size="18" weight="bold" aria-hidden="true" />
    </button>
    <button
      type="button"
      class="rounded-md p-2 text-fg-muted hover:bg-danger-soft hover:text-danger-fg focus:outline-none focus:ring-2 focus:ring-danger"
      aria-label="Delete investment"
      title="Delete investment"
      @click="$emit('deleteInvestment')"
    >
      <PhTrash :size="18" weight="bold" aria-hidden="true" />
    </button>
  </div>
</template>
