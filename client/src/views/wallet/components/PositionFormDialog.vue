<script setup lang="ts">
import FilledButton from '@/components/buttons/FilledButton.vue'
import ModalDialog from '@/components/dialogs/ModalDialog.vue'
import type { InvestmentType } from '@/entities/InvestmentEntity'
import type { PositionForm } from '../investmentFields'
import PositionFields from './PositionFields.vue'

defineProps<{
  investmentName: string
  open: boolean
  saving: boolean
  type: InvestmentType
}>()

const position = defineModel<PositionForm>('position', { required: true })

defineEmits<{
  close: []
  submit: []
}>()
</script>

<template>
  <ModalDialog :open="open" :title="`Record balance · ${investmentName}`" @close="$emit('close')">
    <form class="space-y-4" @submit.prevent="$emit('submit')">
      <p class="text-sm text-fg-muted">
        A balance on a date that already has one replaces it.
      </p>

      <PositionFields v-model="position" :type="type" />

      <div class="flex justify-end gap-3 pt-2">
        <FilledButton
          text="Cancel"
          color="stone"
          type="button"
          :disabled="saving"
          @click="$emit('close')"
        />

        <FilledButton
          :text="saving ? 'Saving...' : 'Save balance'"
          type="submit"
          :disabled="saving"
        />
      </div>
    </form>
  </ModalDialog>
</template>
