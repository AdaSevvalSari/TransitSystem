import axios from 'axios'

// Tüm istekler backend'e (TransitSystem.Api) gider. Adres .env.development dosyasından gelir.
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 10000,
})

/**
 * Backend'in döndürdüğü hatayı (ProblemDetails) kullanıcıya gösterilecek metne çevirir.
 */
export function getErrorMessage(error) {
  if (!error.response) {
    return `Sunucuya ulaşılamadı. Backend çalışıyor mu? (${import.meta.env.VITE_API_URL})`
  }
  const problem = error.response.data
  return problem?.detail ?? problem?.title ?? `İstek başarısız oldu (HTTP ${error.response.status}).`
}
