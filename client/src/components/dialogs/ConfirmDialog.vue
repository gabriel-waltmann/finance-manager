<script setup lang="ts">
import ModalDialog from './ModalDialog.vue'

defineProps<{
  open: boolean
  title: string
  message: string
  confirmLabel?: string
  busy?: boolean
  busyLabel?: string
}>()

defineEmits<{
  cancel: []
  confirm: []
}>()
</script>

<template>
  <ModalDialog :open="open" :title="title" @close="$emit('cancel')">
    <p class="text-sm leading-6 text-fg-muted">{{ message }}</p>
    <div class="mt-6 flex justify-end gap-3">
      <button
        type="button"
        class="rounded-md border border-line-strong px-4 py-2 text-sm font-medium text-fg-muted hover:bg-surface-muted focus:outline-none focus:ring-2 focus:ring-accent"
        :disabled="busy"
        @click="$emit('cancel')"
      >
        Cancel
      </button>
      <button
        type="button"
        class="rounded-md bg-danger px-4 py-2 text-sm font-medium text-on-accent hover:bg-danger-hover focus:outline-none focus:ring-2 focus:ring-danger disabled:cursor-not-allowed disabled:opacity-60"
        :disabled="busy"
        @click="$emit('confirm')"
      >
        {{ busy ? (busyLabel ?? 'Deleting...') : (confirmLabel ?? 'Delete') }}
      </button>
    </div>
  </ModalDialog>
</template>
