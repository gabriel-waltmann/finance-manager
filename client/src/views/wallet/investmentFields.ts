import type {
  InvestmentPositionPayload,
  InvestmentType,
  PositionValues,
  StatementPreviewRow,
} from '@/entities/InvestmentEntity'

export const INVESTMENT_TYPE_LABELS: Record<InvestmentType, string> = {
  Cdb: 'CDB',
  TesouroDireto: 'Tesouro Direto',
  Stock: 'Stock',
  Fii: 'FII',
  Other: 'Other',
  Crypto: 'Crypto',
}

// Fixed slot per type (INVESTMENT_TYPES order), so a color never moves when a type is absent.
export const INVESTMENT_TYPE_COLORS: Record<InvestmentType, string> = {
  Cdb: 'bg-series-1',
  TesouroDireto: 'bg-series-2',
  Stock: 'bg-series-3',
  Fii: 'bg-series-4',
  Other: 'bg-series-5',
  Crypto: 'bg-series-6',
}

export interface AllocationItem {
  type: InvestmentType
  label: string
  colorClass: string
  amount: number
  percent: number
}

export interface PositionFieldVisibility {
  ticker: boolean
  maturity: boolean
  quantity: boolean
  investedAmount: boolean
  incomeTax: boolean
  iof: boolean
  fees: boolean
}

const ALL_FIELDS: PositionFieldVisibility = {
  ticker: true,
  maturity: true,
  quantity: true,
  investedAmount: true,
  incomeTax: true,
  iof: true,
  fees: true,
}

const FIELDS_BY_TYPE: Record<InvestmentType, PositionFieldVisibility> = {
  Cdb: {
    ticker: false,
    maturity: false,
    quantity: false,
    investedAmount: false,
    incomeTax: true,
    iof: true,
    fees: false,
  },
  TesouroDireto: { ...ALL_FIELDS, ticker: false },
  Stock: {
    ticker: true,
    maturity: false,
    quantity: true,
    investedAmount: false,
    incomeTax: false,
    iof: false,
    fees: false,
  },
  Fii: {
    ticker: true,
    maturity: false,
    quantity: true,
    investedAmount: false,
    incomeTax: false,
    iof: false,
    fees: false,
  },
  Other: ALL_FIELDS,
  Crypto: {
    ticker: true,
    maturity: false,
    quantity: true,
    investedAmount: true,
    incomeTax: false,
    iof: false,
    fees: false,
  },
}

export function positionFieldsFor(type: InvestmentType): PositionFieldVisibility {
  return FIELDS_BY_TYPE[type]
}

export function liquidityLabel(days: number): string {
  return `D+${days}`
}

// Form values are strings, as CurrencyInput and NumberInput produce them.
export interface PositionForm {
  date: string
  quantity: string
  investedAmount: string
  grossBalance: string
  incomeTax: string
  iof: string
  fees: string
}

// One editable row of the statement review: the parsed row, its values as form
// strings, and whether the user keeps it.
export interface StatementReviewRow {
  key: string
  included: boolean
  matched: boolean
  row: StatementPreviewRow
  form: PositionForm
}

export function positionFormFrom(values: PositionValues | null, date: string): PositionForm {
  return {
    date,
    quantity: values?.quantity?.toString() ?? '',
    investedAmount: values?.investedAmount?.toFixed(2) ?? '',
    grossBalance: values ? values.grossBalance.toFixed(2) : '',
    incomeTax: values ? values.incomeTax.toFixed(2) : '',
    iof: values ? values.iof.toFixed(2) : '',
    fees: values ? values.fees.toFixed(2) : '',
  }
}

// Hidden fields submit 0 for the required amounts and null for quantity and invested amount.
export function toPositionValues(type: InvestmentType, form: PositionForm): PositionValues {
  const fields = positionFieldsFor(type)

  return {
    quantity: fields.quantity ? optionalNumber(form.quantity) : null,
    investedAmount: fields.investedAmount ? optionalNumber(form.investedAmount) : null,
    grossBalance: optionalNumber(form.grossBalance) ?? 0,
    incomeTax: fields.incomeTax ? optionalNumber(form.incomeTax) ?? 0 : 0,
    iof: fields.iof ? optionalNumber(form.iof) ?? 0 : 0,
    fees: fields.fees ? optionalNumber(form.fees) ?? 0 : 0,
  }
}

export function toPositionPayload(
  type: InvestmentType,
  form: PositionForm,
): InvestmentPositionPayload {
  return { date: form.date, ...toPositionValues(type, form) }
}

export function netBalanceOf(values: PositionValues): number {
  const cents = Math.round(
    (values.grossBalance - values.incomeTax - values.iof - values.fees) * 100,
  )

  return cents / 100
}

function optionalNumber(value: string): number | null {
  if (value.trim() === '') {
    return null
  }

  const amount = Number(value)
  return Number.isFinite(amount) ? amount : null
}
