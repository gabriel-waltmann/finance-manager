<script setup lang="ts">
import FilledButton from '@/components/buttons/FilledButton.vue'
import ModalDialog from '@/components/dialogs/ModalDialog.vue'
import CurrencyInput from '@/components/inputs/CurrencyInput.vue'
import FileInput from '@/components/inputs/FileInput.vue'
import NumberInput from '@/components/inputs/NumberInput.vue'
import { displayBRLCurrency, displayDate } from '@/lib/format'
import {
  INVESTMENT_TYPE_LABELS,
  netBalanceOf,
  positionFieldsFor,
  toPositionValues,
  type StatementReviewRow,
} from '../investmentFields'

defineProps<{
  date: string | null
  importing: boolean
  includedCount: number
  open: boolean
  reading: boolean
  rows: StatementReviewRow[]
  step: 'choose' | 'review'
}>()

const file = defineModel<File | null>('file', { required: true })

defineEmits<{
  close: []
  confirm: []
  read: []
}>()

function netOf(row: StatementReviewRow): string {
  return displayBRLCurrency(netBalanceOf(toPositionValues(row.row.type, row.form)))
}
</script>

<template>
  <ModalDialog :open="open" size="xl" title="Import custody statement" @close="$emit('close')">
    <form v-if="step === 'choose'" class="space-y-4" @submit.prevent="$emit('read')">
      <p class="text-sm text-fg-muted">
        Choose the Nubank “Extrato de Custódia” PDF. Nothing is saved until you review the rows and confirm.
      </p>

      <FileInput v-model="file" label="Statement (PDF)" accept=".pdf,application/pdf" required />

      <div class="flex justify-end gap-3 pt-2">
        <FilledButton text="Cancel" color="stone" type="button" :disabled="reading" @click="$emit('close')" />
        <FilledButton
          :text="reading ? 'Reading...' : 'Read statement'"
          type="submit"
          :disabled="reading || file === null"
        />
      </div>
    </form>

    <form v-else class="space-y-4" @submit.prevent="$emit('confirm')">
      <p class="text-sm text-fg-muted">
        Statement date:
        <span class="font-medium text-fg">{{ date ? displayDate(date) : '—' }}</span>.
        New rows create an investment; matched rows replace that day's balance.
      </p>

      <div class="overflow-x-auto rounded-lg border border-line">
        <table class="min-w-full text-sm">
          <thead class="bg-surface-muted text-left text-xs font-medium text-fg-muted">
            <tr>
              <th class="px-3 py-2">Include</th>
              <th class="px-3 py-2">Status</th>
              <th class="px-3 py-2">Investment</th>
              <th class="px-3 py-2">Quantity</th>
              <th class="px-3 py-2">Gross</th>
              <th class="px-3 py-2">IR</th>
              <th class="px-3 py-2">IOF</th>
              <th class="px-3 py-2">Fees</th>
              <th class="px-3 py-2 text-right">Net</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-line">
            <tr
              v-for="row in rows"
              :key="row.key"
              class="align-middle"
              :class="{ 'opacity-60': !row.included }"
            >
              <td class="px-3 py-2">
                <input
                  v-model="row.included"
                  type="checkbox"
                  class="size-4 accent-accent"
                  :aria-label="`Include ${row.row.name}`"
                />
              </td>
              <td class="px-3 py-2">
                <span
                  class="rounded-full px-2 py-0.5 text-xs font-medium"
                  :class="row.matched ? 'bg-surface-muted text-fg-muted' : 'bg-accent-soft text-accent-fg'"
                >
                  {{ row.matched ? 'Matched' : 'New' }}
                </span>
              </td>
              <td class="min-w-48 px-3 py-2">
                <p class="font-medium text-fg">{{ row.row.name }}</p>
                <p class="text-xs text-fg-subtle">
                  {{ INVESTMENT_TYPE_LABELS[row.row.type] }}<template v-if="row.row.ticker"> · {{ row.row.ticker }}</template>
                </p>
              </td>
              <td class="w-28 px-3 py-2">
                <NumberInput
                  v-if="positionFieldsFor(row.row.type).quantity"
                  v-model="row.form.quantity"
                  label="Quantity"
                  hide-label
                  :min="0"
                />
              </td>
              <td class="w-36 px-3 py-2">
                <CurrencyInput v-model="row.form.grossBalance" label="Gross" hide-label required />
              </td>
              <td class="w-32 px-3 py-2">
                <CurrencyInput
                  v-if="positionFieldsFor(row.row.type).incomeTax"
                  v-model="row.form.incomeTax"
                  label="IR"
                  hide-label
                />
              </td>
              <td class="w-32 px-3 py-2">
                <CurrencyInput
                  v-if="positionFieldsFor(row.row.type).iof"
                  v-model="row.form.iof"
                  label="IOF"
                  hide-label
                />
              </td>
              <td class="w-32 px-3 py-2">
                <CurrencyInput
                  v-if="positionFieldsFor(row.row.type).fees"
                  v-model="row.form.fees"
                  label="Fees"
                  hide-label
                />
              </td>
              <td class="whitespace-nowrap px-3 py-2 text-right font-medium text-fg">{{ netOf(row) }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="flex justify-end gap-3 pt-2">
        <FilledButton text="Cancel" color="stone" type="button" :disabled="importing" @click="$emit('close')" />
        <FilledButton
          :text="importing ? 'Importing...' : `Import ${includedCount} ${includedCount === 1 ? 'row' : 'rows'}`"
          type="submit"
          :disabled="importing || includedCount === 0"
        />
      </div>
    </form>
  </ModalDialog>
</template>
