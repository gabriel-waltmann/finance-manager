<script setup lang="ts">
import { displayBRLCurrency } from '@/lib/format'

defineProps<{
  amount: number
  loading: boolean
  unavailable: boolean
}>()
</script>

<template>
  <div
    class="rounded-lg border border-line bg-surface px-4 py-4"
    aria-live="polite"
  >
    <p class="text-sm font-medium text-fg-muted">Amount total</p>

    <p v-if="loading" class="mt-1 text-sm text-fg-subtle" role="status">
      Loading total...
    </p>
    <p v-else-if="unavailable" class="mt-1 text-sm text-fg-subtle">
      Unavailable
    </p>
    <p v-else class="mt-1 text-2xl font-semibold text-fg">
      {{ displayBRLCurrency(amount) }}
    </p>
  </div>
</template>
