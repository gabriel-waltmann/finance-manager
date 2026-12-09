import { useMutation, useQuery, useQueryClient } from '@tanstack/vue-query'
import { InvestmentController } from '../controllers/InvestmentController'
import type {
  CreateInvestmentPayload,
  ImportStatementPayload,
  InvestmentPayload,
  InvestmentPositionPayload,
  StatementPreviewEntity,
} from '../entities/InvestmentEntity'
import { financeKeys } from './queryKeys'

export type SaveInvestmentVariables =
  | { id?: undefined; payload: CreateInvestmentPayload }
  | { id: string; payload: InvestmentPayload }

export interface RecordPositionVariables {
  id: string
  payload: InvestmentPositionPayload
}

interface MutationOptions<TVariables, TResult = void> {
  onSuccess?: (result: TResult, variables: TVariables) => void
  onError?: (error: Error) => void
}

export function useInvestmentsQuery() {
  return useQuery({
    queryKey: financeKeys.investments(),
    queryFn: ({ signal }) => InvestmentController.list(signal),
  })
}

// Every wallet mutation refreshes the one wallet query.
function useInvalidateInvestments() {
  const queryClient = useQueryClient()

  return () => queryClient.invalidateQueries({ queryKey: financeKeys.investments() })
}

export function useSaveInvestmentMutation(
  options: MutationOptions<SaveInvestmentVariables> = {},
) {
  const invalidate = useInvalidateInvestments()

  return useMutation({
    mutationFn: async (variables: SaveInvestmentVariables) => {
      if (variables.id === undefined) {
        await InvestmentController.create(variables.payload)
      } else {
        await InvestmentController.update(variables.id, variables.payload)
      }
    },
    onSuccess: (result, variables) => options.onSuccess?.(result, variables),
    onError: (error) => options.onError?.(error),
    onSettled: invalidate,
  })
}

export function useDeleteInvestmentMutation(options: MutationOptions<string> = {}) {
  const invalidate = useInvalidateInvestments()

  return useMutation({
    mutationFn: (id: string) => InvestmentController.delete(id),
    onSuccess: (result, variables) => options.onSuccess?.(result, variables),
    onError: (error) => options.onError?.(error),
    onSettled: invalidate,
  })
}

export function useRecordPositionMutation(
  options: MutationOptions<RecordPositionVariables> = {},
) {
  const invalidate = useInvalidateInvestments()

  return useMutation({
    mutationFn: async ({ id, payload }: RecordPositionVariables) => {
      await InvestmentController.recordPosition(id, payload)
    },
    onSuccess: (result, variables) => options.onSuccess?.(result, variables),
    onError: (error) => options.onError?.(error),
    onSettled: invalidate,
  })
}

export function usePreviewStatementMutation(
  options: MutationOptions<File, StatementPreviewEntity> = {},
) {
  const invalidate = useInvalidateInvestments()

  return useMutation({
    mutationFn: (file: File) => InvestmentController.previewStatement(file),
    onSuccess: (result, variables) => options.onSuccess?.(result, variables),
    onError: (error) => options.onError?.(error),
    onSettled: invalidate,
  })
}

export function useImportStatementMutation(
  options: MutationOptions<ImportStatementPayload> = {},
) {
  const invalidate = useInvalidateInvestments()

  return useMutation({
    mutationFn: (payload: ImportStatementPayload) => InvestmentController.importStatement(payload),
    onSuccess: (result, variables) => options.onSuccess?.(result, variables),
    onError: (error) => options.onError?.(error),
    onSettled: invalidate,
  })
}
