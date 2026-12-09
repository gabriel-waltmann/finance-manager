import type {
  CreateInvestmentPayload,
  ImportStatementPayload,
  InvestmentPayload,
  InvestmentPositionEntity,
  InvestmentPositionPayload,
  ListInvestmentResponse,
  StatementPreviewEntity,
  WalletItemEntity,
} from '../entities/InvestmentEntity'
import { apiRequest } from '../api/http'

export class InvestmentController {
  static list(signal?: AbortSignal): Promise<ListInvestmentResponse> {
    return apiRequest<ListInvestmentResponse>('/investments', { signal })
  }

  static create(payload: CreateInvestmentPayload): Promise<WalletItemEntity> {
    return apiRequest<WalletItemEntity>('/investment', {
      method: 'POST',
      data: payload,
    })
  }

  static async update(id: string, payload: InvestmentPayload): Promise<void> {
    await apiRequest<void>(`/investment/${id}`, {
      method: 'PUT',
      data: payload,
    })
  }

  static async delete(id: string): Promise<void> {
    await apiRequest<void>(`/investment/${id}`, { method: 'DELETE' })
  }

  static recordPosition(
    id: string,
    payload: InvestmentPositionPayload,
  ): Promise<InvestmentPositionEntity> {
    return apiRequest<InvestmentPositionEntity>(`/investment/${id}/position`, {
      method: 'POST',
      data: payload,
    })
  }

  static previewStatement(file: File): Promise<StatementPreviewEntity> {
    const data = new FormData()
    data.append('File', file)

    return apiRequest<StatementPreviewEntity>('/investments/statement/preview', {
      method: 'POST',
      data,
    })
  }

  static async importStatement(payload: ImportStatementPayload): Promise<void> {
    await apiRequest<void>('/investments/statement', {
      method: 'POST',
      data: payload,
    })
  }
}
