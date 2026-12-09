<script setup lang="ts">
import { displayBRLCurrency } from '@/lib/format'

const props = defineProps<{
  gross: number
  loading: boolean
  net: number
  taxes: number
}>()

const cards = [
  { label: 'Gross', value: () => props.gross },
  { label: 'Estimated taxes', value: () => props.taxes },
  { label: 'Net', value: () => props.net },
]
</script>

<template>
  <div class="grid gap-3 sm:grid-cols-3" aria-live="polite">
    <div
      v-for="card in cards"
      :key="card.label"
      class="rounded-lg border border-line bg-surface px-4 py-4"
    >
      <p class="text-sm font-medium text-fg-muted">{{ card.label }}</p>
      <p v-if="loading" class="mt-1 text-sm text-fg-subtle" role="status">Loading total...</p>
      <p v-else class="mt-1 text-2xl font-semibold text-fg">
        {{ displayBRLCurrency(card.value()) }}
      </p>
    </div>
  </div>
</template>
