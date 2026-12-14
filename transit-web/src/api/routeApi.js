import { apiClient } from './client'

// direction: 0 gidiş, 1 dönüş

export async function getRoutes() {
  const { data } = await apiClient.get('/api/routes')
  return data
}

export async function getRoute(routeId) {
  const { data } = await apiClient.get(`/api/routes/${routeId}`)
  return data
}

export async function getRoutePath(routeId, direction) {
  const { data } = await apiClient.get(`/api/routes/${routeId}/directions/${direction}/path`)
  return data
}

export async function getRouteStops(routeId, direction) {
  const { data } = await apiClient.get(`/api/routes/${routeId}/directions/${direction}/stops`)
  return data
}
