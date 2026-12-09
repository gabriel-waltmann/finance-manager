<script setup lang="ts">
import DataTable from '@/components/tables/DataTable.vue'
import type { DataTableHeader, DataTableRow } from '@/components/tables/types'

defineProps<{
  error: string
  headers: DataTableHeader[]
  loading: boolean
  retry: () => void
  rows: DataTableRow[]
}>()
</script>

<template>
  <!-- GET /investments returns the whole wallet, so this table is deliberately not paged. -->
  <DataTable
    :headers="headers"
    :rows="rows"
    :error="error"
    :loading="loading"
    loading-label="Loading wallet..."
    empty-label="No investments yet."
    retry-label="Retry loading wallet"
    :retry="retry"
  />
</template>
