import { apiClient } from './client'

export async function getLiveBuses(routeId) {
  const { data } = await apiClient.get('/api/buses/live', { params: { routeId } })
  return data
}
