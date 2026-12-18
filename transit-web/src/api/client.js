import axios from 'axios'
import { API_TIMEOUT_MS } from '../constants'

// Adres .env.development'tan gelir.
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: API_TIMEOUT_MS,
})

// ProblemDetails hatasını okunur metne çevirir.
export function getErrorMessage(error) {
  if (!error.response) {
    return `Sunucuya ulaşılamadı. Backend çalışıyor mu? (${import.meta.env.VITE_API_URL})`
  }
  const problem = error.response.data
  return problem?.detail ?? problem?.title ?? `İstek başarısız oldu (HTTP ${error.response.status}).`
}
