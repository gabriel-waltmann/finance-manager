<script setup lang="ts">
import { computed } from 'vue'
import FilledButton from '@/components/buttons/FilledButton.vue'
import ModalDialog from '@/components/dialogs/ModalDialog.vue'
import DateInput from '@/components/inputs/DateInput.vue'
import NumberInput from '@/components/inputs/NumberInput.vue'
import SelectInput from '@/components/inputs/SelectInput.vue'
import TextInput from '@/components/inputs/TextInput.vue'
import { INVESTMENT_TYPES, type InvestmentType } from '@/entities/InvestmentEntity'
import {
  INVESTMENT_TYPE_LABELS,
  positionFieldsFor,
  type PositionForm,
} from '../investmentFields'
import PositionFields from './PositionFields.vue'

defineProps<{
  editing: boolean
  open: boolean
  saving: boolean
}>()

const type = defineModel<InvestmentType>('type', { required: true })
const name = defineModel<string>('name', { required: true })
const ticker = defineModel<string>('ticker', { required: true })
const institution = defineModel<string>('institution', { required: true })
const maturityDate = defineModel<string>('maturityDate', { required: true })
const liquidityDays = defineModel<string>('liquidityDays', { required: true })
const position = defineModel<PositionForm>('position', { required: true })

defineEmits<{
  close: []
  submit: []
}>()

const typeOptions = INVESTMENT_TYPES.map((value) => ({
  label: INVESTMENT_TYPE_LABELS[value],
  value,
}))
const fields = computed(() => positionFieldsFor(type.value))
const typeModel = computed({
  get: () => type.value as string,
  set: (value: string) => {
    type.value = value as InvestmentType
  },
})
</script>

<template>
  <ModalDialog :open="open" :title="editing ? 'Edit investment' : 'New investment'" @close="$emit('close')">
    <form class="space-y-4" @submit.prevent="$emit('submit')">
      <div class="grid gap-4 sm:grid-cols-2">
        <SelectInput v-model="typeModel" label="Type" :options="typeOptions" required />

        <TextInput v-model="institution" label="Institution" :max-length="120" required />

        <TextInput v-model="name" label="Name" :max-length="120" required />

        <TextInput v-if="fields.ticker" v-model="ticker" label="Ticker" :max-length="12" />

        <DateInput v-if="fields.maturity" v-model="maturityDate" label="Maturity" />

        <NumberInput
          v-model="liquidityDays"
          label="Liquidity (business days)"
          :min="0"
          :max="365"
          :step="1"
          required
        />
      </div>

      <fieldset v-if="!editing" class="space-y-3 border-t border-line pt-4">
        <legend class="text-sm font-semibold text-fg">First balance</legend>
        <PositionFields v-model="position" :type="type" />
      </fieldset>

      <div class="flex justify-end gap-3 pt-2">
        <FilledButton
          text="Cancel"
          color="stone"
          type="button"
          :disabled="saving"
          @click="$emit('close')"
        />

        <FilledButton
          :text="saving ? 'Saving...' : 'Save'"
          type="submit"
          :disabled="saving"
        />
      </div>
    </form>
  </ModalDialog>
</template>
