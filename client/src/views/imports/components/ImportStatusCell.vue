<script setup lang="ts">
import type { FileProcessingStatus } from '@/entities/TransactionImportEntity'

defineProps<{
  status: FileProcessingStatus
}>()

function statusClasses(status: FileProcessingStatus): string {
  switch (status) {
    case 'Submitted':
      return 'bg-sky-50 text-sky-700 ring-sky-600/20 dark:bg-sky-950 dark:text-sky-300 dark:ring-sky-400/30'
    case 'Processing':
      return 'bg-amber-50 text-amber-700 ring-amber-600/20 dark:bg-amber-950 dark:text-amber-300 dark:ring-amber-400/30'
    case 'Finished':
      return 'bg-accent-soft text-accent-fg ring-accent/20'
    case 'Failed':
      return 'bg-danger-soft text-danger-fg ring-danger/20'
  }
}
</script>

<template>
  <span
    class="inline-flex rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset"
    :class="statusClasses(status)"
  >
    {{ status }}
  </span>
</template>
