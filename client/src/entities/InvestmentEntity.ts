import type { Id, TimestampedEntity } from './Entity'

export type InvestmentType = 'Cdb' | 'TesouroDireto' | 'Stock' | 'Fii' | 'Other' | 'Crypto'

// Display and color order. A type keeps its slot even when it has no holdings.
export const INVESTMENT_TYPES: InvestmentType[] = [
  'Cdb',
  'TesouroDireto',
  'Stock',
  'Fii',
  'Other',
  'Crypto',
]

export interface InvestmentEntity extends TimestampedEntity {
  type: InvestmentType
  name: string
  ticker: string | null
  institution: string
  maturityDate: string | null
  liquidityDays: number
}

export interface PositionValues {
  quantity: number | null
  investedAmount: number | null
  grossBalance: number
  incomeTax: number
  iof: number
  fees: number
}

export interface InvestmentPositionEntity extends PositionValues {
  id: Id
  investmentId: Id
  date: string
  netBalance: number
  fileId: Id | null
  created_at: string
  updated_at: string | null
}

export interface WalletItemEntity {
  investment: InvestmentEntity
  latestPosition: InvestmentPositionEntity | null
}

export interface ListInvestmentResponse {
  investments: WalletItemEntity[]
}

export interface InvestmentPositionPayload extends PositionValues {
  date: string
}

export interface InvestmentPayload {
  type: InvestmentType
  name: string
  ticker: string | null
  institution: string
  maturityDate: string | null
  liquidityDays: number
}

export interface CreateInvestmentPayload extends InvestmentPayload {
  position: InvestmentPositionPayload | null
}

export interface StatementPreviewRow {
  matchedInvestmentId: Id | null
  type: InvestmentType
  name: string
  ticker: string | null
  institution: string
  maturityDate: string | null
  liquidityDays: number
  position: PositionValues
}

export interface StatementPreviewEntity {
  fileId: Id
  date: string
  rows: StatementPreviewRow[]
}

export interface ImportStatementPayload {
  fileId: Id
  date: string
  rows: StatementPreviewRow[]
}
