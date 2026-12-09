<script setup lang="ts">
import FilledButton from '@/components/buttons/FilledButton.vue'
import ConfirmDialog from '@/components/dialogs/ConfirmDialog.vue'
import ViewHeader from '@/components/headers/ViewHeader.vue'
import InvestmentFormDialog from './components/InvestmentFormDialog.vue'
import PositionFormDialog from './components/PositionFormDialog.vue'
import StatementReviewDialog from './components/StatementReviewDialog.vue'
import WalletAllocation from './components/WalletAllocation.vue'
import WalletSummaryCards from './components/WalletSummaryCards.vue'
import WalletTable from './components/WalletTable.vue'
import { useController } from './useController'

const {
  allocation,
  closeStatement,
  confirmStatement,
  importingStatement,
  includedCount,
  openStatement,
  readStatement,
  readingStatement,
  reviewRows,
  statementFile,
  statementOpen,
  statementPreview,
  statementStep,
  cancelDelete,
  closeForm,
  closePositionForm,
  deleteTarget,
  deleting,
  editing,
  error,
  executeDelete,
  form,
  formOpen,
  formPosition,
  loadData,
  loading,
  openCreateForm,
  positionForm,
  positionTarget,
  recording,
  saving,
  submitForm,
  submitPosition,
  tableHeaders,
  tableRows,
  totals,
} = useController()
</script>

<template>
  <section class="space-y-5">
    <ViewHeader title="Wallet">
      <template #actions>
        <FilledButton text="Import statement" color="stone" @click="openStatement" />
        <FilledButton text="New investment" @click="openCreateForm" />
      </template>
    </ViewHeader>

    <WalletSummaryCards
      :gross="totals.gross"
      :taxes="totals.taxes"
      :net="totals.net"
      :loading="loading"
    />

    <WalletAllocation :items="allocation" />

    <WalletTable
      :headers="tableHeaders"
      :rows="tableRows"
      :error="error"
      :loading="loading"
      :retry="loadData"
    />
  </section>

  <InvestmentFormDialog
    v-model:type="form.type"
    v-model:name="form.name"
    v-model:ticker="form.ticker"
    v-model:institution="form.institution"
    v-model:maturity-date="form.maturityDate"
    v-model:liquidity-days="form.liquidityDays"
    v-model:position="formPosition"
    :editing="editing !== null"
    :open="formOpen"
    :saving="saving"
    @close="closeForm"
    @submit="submitForm"
  />

  <PositionFormDialog
    v-if="positionTarget"
    v-model:position="positionForm"
    :investment-name="positionTarget.investment.name"
    :type="positionTarget.investment.type"
    :open="positionTarget !== null"
    :saving="recording"
    @close="closePositionForm"
    @submit="submitPosition"
  />

  <StatementReviewDialog
    v-model:file="statementFile"
    :date="statementPreview?.date ?? null"
    :importing="importingStatement"
    :included-count="includedCount"
    :open="statementOpen"
    :reading="readingStatement"
    :rows="reviewRows"
    :step="statementStep"
    @close="closeStatement"
    @confirm="confirmStatement"
    @read="readStatement"
  />

  <ConfirmDialog
    :open="deleteTarget !== null"
    title="Delete investment"
    message="This investment will be marked as deleted. Its recorded balances are kept."
    :busy="deleting"
    @cancel="cancelDelete"
    @confirm="executeDelete"
  />
</template>
