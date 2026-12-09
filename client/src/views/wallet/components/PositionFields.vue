<script setup lang="ts">
import { computed } from 'vue'
import CurrencyInput from '@/components/inputs/CurrencyInput.vue'
import DateInput from '@/components/inputs/DateInput.vue'
import NumberInput from '@/components/inputs/NumberInput.vue'
import type { InvestmentType } from '@/entities/InvestmentEntity'
import { displayBRLCurrency } from '@/lib/format'
import {
  netBalanceOf,
  positionFieldsFor,
  toPositionValues,
  type PositionForm,
} from '../investmentFields'

const props = defineProps<{
  type: InvestmentType
}>()

const position = defineModel<PositionForm>({ required: true })

const fields = computed(() => positionFieldsFor(props.type))
const netBalance = computed(() => netBalanceOf(toPositionValues(props.type, position.value)))
</script>

<template>
  <div class="space-y-4">
    <div class="grid gap-4 sm:grid-cols-2">
      <DateInput v-model="position.date" label="Balance date" required />

      <NumberInput
        v-if="fields.quantity"
        v-model="position.quantity"
        label="Quantity"
        :min="0"
      />

      <CurrencyInput
        v-if="fields.investedAmount"
        v-model="position.investedAmount"
        label="Invested amount"
      />

      <CurrencyInput v-model="position.grossBalance" label="Gross balance" required />

      <CurrencyInput v-if="fields.incomeTax" v-model="position.incomeTax" label="IR" />

      <CurrencyInput v-if="fields.iof" v-model="position.iof" label="IOF" />

      <CurrencyInput v-if="fields.fees" v-model="position.fees" label="Fees" />
    </div>

    <p class="flex items-center justify-between rounded-md bg-surface-muted px-3 py-2 text-sm">
      <span class="font-medium text-fg-muted">Net balance</span>
      <span class="font-semibold text-fg" aria-live="polite">{{ displayBRLCurrency(netBalance) }}</span>
    </p>
  </div>
</template>
