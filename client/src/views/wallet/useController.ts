import { computed, reactive, ref, watch } from 'vue'
import type { DataTableHeader, DataTableRow } from '@/components/tables/types'
import {
  INVESTMENT_TYPES,
  type CreateInvestmentPayload,
  type InvestmentPayload,
  type InvestmentType,
  type StatementPreviewEntity,
  type WalletItemEntity,
} from '@/entities/InvestmentEntity'
import { displayBRLCurrency, displayDate, displayPercent, inputDate, todayInputDate } from '@/lib/format'
import {
  useDeleteInvestmentMutation,
  useImportStatementMutation,
  useInvestmentsQuery,
  usePreviewStatementMutation,
  useRecordPositionMutation,
  useSaveInvestmentMutation,
} from '@/queries/InvestmentQueries'
import { useToast } from '@/stores/toast'
import InvestmentActionsCell from './components/InvestmentActionsCell.vue'
import InvestmentNameCell from './components/InvestmentNameCell.vue'
import {
  INVESTMENT_TYPE_COLORS,
  INVESTMENT_TYPE_LABELS,
  liquidityLabel,
  positionFieldsFor,
  positionFormFrom,
  toPositionPayload,
  toPositionValues,
  type AllocationItem,
  type PositionForm,
  type StatementReviewRow,
} from './investmentFields'

const tableHeaders: DataTableHeader[] = [
  { key: 'name', label: 'Name', class: 'min-w-56' },
  { key: 'type', label: 'Type', class: 'min-w-32' },
  { key: 'quantity', label: 'Quantity', align: 'right' },
  { key: 'gross', label: 'Gross', align: 'right', class: 'min-w-32' },
  { key: 'taxes', label: 'Taxes', align: 'right', class: 'min-w-28' },
  { key: 'net', label: 'Net', align: 'right', class: 'min-w-32' },
  { key: 'share', label: '% of wallet', align: 'right' },
  { key: 'liquidity', label: 'Liquidity', align: 'right' },
  { key: 'updated', label: 'Updated', class: 'min-w-28' },
  { key: 'actions', label: 'Actions', align: 'right', class: 'w-44' },
]

const EMPTY = '—'

export function useController() {
  const toast = useToast()

  const investmentsQuery = useInvestmentsQuery()
  const items = computed(() => investmentsQuery.data.value?.investments ?? [])
  const loading = computed(() => investmentsQuery.isPending.value)
  const error = computed(() => readError(investmentsQuery.error.value))

  const positions = computed(() =>
    items.value.flatMap((item) => (item.latestPosition ? [item.latestPosition] : [])),
  )
  const totals = computed(() => ({
    gross: sum(positions.value.map((position) => position.grossBalance)),
    taxes: sum(positions.value.map((position) => position.incomeTax + position.iof + position.fees)),
    net: sum(positions.value.map((position) => position.netBalance)),
  }))

  const allocation = computed<AllocationItem[]>(() => {
    const net = totals.value.net
    if (net <= 0) {
      return []
    }

    return INVESTMENT_TYPES.flatMap((type) => {
      const amount = sum(items.value
        .filter((item) => item.investment.type === type)
        .map((item) => item.latestPosition?.netBalance ?? 0))

      return amount > 0
        ? [{
            type,
            label: INVESTMENT_TYPE_LABELS[type],
            colorClass: INVESTMENT_TYPE_COLORS[type],
            amount,
            percent: (amount / net) * 100,
          }]
        : []
    })
  })

  const tableRows = computed<DataTableRow[]>(() =>
    items.value.map((item) => {
      const position = item.latestPosition
      const net = totals.value.net

      return {
        key: item.investment.id,
        cells: [
          {
            component: InvestmentNameCell,
            props: { name: item.investment.name, ticker: item.investment.ticker },
          },
          INVESTMENT_TYPE_LABELS[item.investment.type],
          position?.quantity != null ? displayQuantity(position.quantity) : EMPTY,
          position ? displayBRLCurrency(position.grossBalance) : EMPTY,
          position
            ? displayBRLCurrency(position.incomeTax + position.iof + position.fees)
            : EMPTY,
          position ? displayBRLCurrency(position.netBalance) : EMPTY,
          position && net > 0 ? displayPercent((position.netBalance / net) * 100) : EMPTY,
          liquidityLabel(item.investment.liquidityDays),
          position ? displayDate(position.date) : EMPTY,
          {
            component: InvestmentActionsCell,
            props: {
              onDeleteInvestment: () => confirmDelete(item),
              onEdit: () => openEditForm(item),
              onRecordPosition: () => openPositionForm(item),
            },
          },
        ],
      }
    }),
  )

  // Create and edit form.
  const formOpen = ref(false)
  const editing = ref<WalletItemEntity | null>(null)
  const form = reactive({
    type: 'Caixinha' as InvestmentType,
    name: '',
    ticker: '',
    institution: '',
    maturityDate: '',
    liquidityDays: '0',
  })
  const formPosition = ref<PositionForm>(positionFormFrom(null, todayInputDate()))

  const saveMutation = useSaveInvestmentMutation({
    onSuccess: (_result, variables) => {
      toast.success(variables.id ? 'Investment updated' : 'Investment created')
      formOpen.value = false
    },
    onError: (mutationError) => toast.error(readError(mutationError)),
  })
  const saving = computed(() => saveMutation.isPending.value)

  function openCreateForm() {
    editing.value = null
    Object.assign(form, {
      type: 'Caixinha',
      name: '',
      ticker: '',
      institution: '',
      maturityDate: '',
      liquidityDays: '0',
    })
    formPosition.value = positionFormFrom(null, todayInputDate())
    formOpen.value = true
  }

  function openEditForm(item: WalletItemEntity) {
    const investment = item.investment
    editing.value = item
    Object.assign(form, {
      type: investment.type,
      name: investment.name,
      ticker: investment.ticker ?? '',
      institution: investment.institution,
      maturityDate: investment.maturityDate ? inputDate(investment.maturityDate) : '',
      liquidityDays: investment.liquidityDays.toString(),
    })
    formOpen.value = true
  }

  function closeForm() {
    if (!saving.value) {
      formOpen.value = false
    }
  }

  function submitForm() {
    const fields = positionFieldsFor(form.type)
    const payload: InvestmentPayload = {
      type: form.type,
      name: form.name.trim(),
      ticker: fields.ticker ? form.ticker.trim() || null : null,
      institution: form.institution.trim(),
      maturityDate: fields.maturity ? form.maturityDate || null : null,
      liquidityDays: Number(form.liquidityDays) || 0,
    }

    if (editing.value) {
      saveMutation.mutate({ id: editing.value.investment.id, payload })
      return
    }

    // The first balance is optional: it is sent only when a gross balance was entered.
    const createPayload: CreateInvestmentPayload = {
      ...payload,
      position: formPosition.value.grossBalance
        ? toPositionPayload(form.type, formPosition.value)
        : null,
    }
    saveMutation.mutate({ payload: createPayload })
  }

  // Record-balance dialog.
  const positionTarget = ref<WalletItemEntity | null>(null)
  const positionForm = ref<PositionForm>(positionFormFrom(null, todayInputDate()))

  const recordMutation = useRecordPositionMutation({
    onSuccess: () => {
      toast.success('Balance recorded')
      positionTarget.value = null
    },
    onError: (mutationError) => toast.error(readError(mutationError)),
  })
  const recording = computed(() => recordMutation.isPending.value)

  function openPositionForm(item: WalletItemEntity) {
    positionTarget.value = item
    positionForm.value = positionFormFrom(item.latestPosition, todayInputDate())
  }

  function closePositionForm() {
    if (!recording.value) {
      positionTarget.value = null
    }
  }

  function submitPosition() {
    const target = positionTarget.value
    if (!target) {
      return
    }

    recordMutation.mutate({
      id: target.investment.id,
      payload: toPositionPayload(target.investment.type, positionForm.value),
    })
  }

  // Delete confirmation.
  const deleteTarget = ref<WalletItemEntity | null>(null)
  const deleteMutation = useDeleteInvestmentMutation({
    onSuccess: () => {
      toast.success('Investment deleted')
      deleteTarget.value = null
    },
    onError: (mutationError) => toast.error(readError(mutationError)),
  })
  const deleting = computed(() => deleteMutation.isPending.value)

  function confirmDelete(item: WalletItemEntity) {
    deleteTarget.value = item
  }

  function cancelDelete() {
    if (!deleting.value) {
      deleteTarget.value = null
    }
  }

  function executeDelete() {
    if (deleteTarget.value) {
      deleteMutation.mutate(deleteTarget.value.investment.id)
    }
  }

  // Statement import: choose a PDF, review the parsed rows, then confirm.
  const statementOpen = ref(false)
  const statementStep = ref<'choose' | 'review'>('choose')
  const statementFile = ref<File | null>(null)
  const statementPreview = ref<StatementPreviewEntity | null>(null)
  const reviewRows = ref<StatementReviewRow[]>([])
  const includedCount = computed(() => reviewRows.value.filter((row) => row.included).length)

  const previewMutation = usePreviewStatementMutation({
    onSuccess: (preview) => {
      statementPreview.value = preview
      reviewRows.value = preview.rows.map((row, index) => ({
        key: `${index}-${row.type}-${row.ticker ?? row.name}`,
        included: true,
        matched: row.matchedInvestmentId !== null,
        row,
        form: positionFormFrom(row.position, inputDate(preview.date)),
      }))
      statementStep.value = 'review'
    },
    onError: (mutationError) => toast.error(readError(mutationError)),
  })
  const importMutation = useImportStatementMutation({
    onSuccess: () => {
      toast.success('Statement imported')
      statementOpen.value = false
      resetStatement()
    },
    onError: (mutationError) => toast.error(readError(mutationError)),
  })
  const readingStatement = computed(() => previewMutation.isPending.value)
  const importingStatement = computed(() => importMutation.isPending.value)

  function resetStatement() {
    statementStep.value = 'choose'
    statementFile.value = null
    statementPreview.value = null
    reviewRows.value = []
  }

  function openStatement() {
    resetStatement()
    statementOpen.value = true
  }

  function closeStatement() {
    if (!readingStatement.value && !importingStatement.value) {
      statementOpen.value = false
      resetStatement()
    }
  }

  function readStatement() {
    if (statementFile.value) {
      previewMutation.mutate(statementFile.value)
    }
  }

  function confirmStatement() {
    const preview = statementPreview.value
    if (!preview || includedCount.value === 0) {
      return
    }

    importMutation.mutate({
      fileId: preview.fileId,
      date: inputDate(preview.date),
      rows: reviewRows.value
        .filter((row) => row.included)
        .map((row) => ({ ...row.row, position: toPositionValues(row.row.type, row.form) })),
    })
  }

  watch(
    () => investmentsQuery.error.value,
    (queryError) => {
      if (queryError) {
        toast.error(readError(queryError))
      }
    },
  )

  function loadData() {
    void investmentsQuery.refetch()
  }

  return {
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
  }
}

function sum(values: number[]): number {
  return Math.round(values.reduce((total, value) => total + value * 100, 0)) / 100
}

function displayQuantity(value: number): string {
  return new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 8 }).format(value)
}

function readError(err: unknown): string {
  if (!err) {
    return ''
  }

  return err instanceof Error ? err.message : 'Something went wrong'
}
