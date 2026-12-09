<script setup lang="ts">
import { displayBRLCurrency, displayPercent } from '@/lib/format'
import type { AllocationItem } from '../investmentFields'

defineProps<{
  items: AllocationItem[]
}>()

function describe(item: AllocationItem): string {
  return `${item.label} · ${displayBRLCurrency(item.amount)} · ${displayPercent(item.percent)}`
}
</script>

<template>
  <section class="rounded-lg border border-line bg-surface px-4 py-4">
    <h2 class="text-sm font-medium text-fg-muted">Allocation by type</h2>

    <p v-if="items.length === 0" class="mt-3 text-sm text-fg-subtle">
      No balances recorded yet.
    </p>

    <template v-else>
      <!-- Thin bar: 2px surface gaps between segments, rounded only at the two ends. -->
      <div class="mt-3 flex h-2 gap-0.5" role="img" :aria-label="items.map(describe).join('; ')">
        <div
          v-for="item in items"
          :key="item.type"
          class="group relative h-full min-w-1 first:rounded-l-full last:rounded-r-full focus:outline-none focus:ring-2 focus:ring-accent focus:ring-offset-2 focus:ring-offset-surface"
          :class="item.colorClass"
          :style="{ flexGrow: item.amount, flexBasis: 0 }"
          tabindex="0"
          :aria-label="describe(item)"
        >
          <span
            class="pointer-events-none absolute bottom-full left-1/2 z-10 mb-2 hidden -translate-x-1/2 whitespace-nowrap rounded-md border border-line bg-surface px-2 py-1 text-xs text-fg shadow-md group-hover:block group-focus:block"
            role="tooltip"
          >
            {{ describe(item) }}
          </span>
        </div>
      </div>

      <ul class="mt-4 space-y-2">
        <li
          v-for="item in items"
          :key="item.type"
          class="grid grid-cols-[auto_1fr_auto_4rem] items-center gap-3 text-sm"
        >
          <span class="size-3 rounded-sm" :class="item.colorClass" aria-hidden="true"></span>
          <span class="text-fg">{{ item.label }}</span>
          <span class="text-right font-medium text-fg">{{ displayBRLCurrency(item.amount) }}</span>
          <span class="text-right text-fg-muted">{{ displayPercent(item.percent) }}</span>
        </li>
      </ul>
    </template>
  </section>
</template>
