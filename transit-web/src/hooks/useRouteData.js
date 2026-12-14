import { useEffect, useState } from 'react'
import { getRoute, getRoutePath, getRouteStops } from '../api/routeApi'
import { getErrorMessage } from '../api/client'

async function loadRouteData(routeId) {
  const route = await getRoute(routeId)

  // İki yön aynı anda istenir.
  const directions = await Promise.all(
    route.directions.map(async (d) => {
      const [path, stops] = await Promise.all([
        getRoutePath(routeId, d.direction),
        getRouteStops(routeId, d.direction),
      ])
      return { direction: d.direction, name: d.name, path, stops }
    }),
  )

  return { route, directions }
}

// directions: [{ direction, name, path, stops }]
export function useRouteData(routeId) {
  const [reloadKey, setReloadKey] = useState(0)
  const [result, setResult] = useState({ key: null, route: null, directions: [], error: null })

  // Sonuç bu anahtarla eşleşince yükleme bitmiş sayılır.
  const key = routeId == null ? null : `${routeId}:${reloadKey}`

  useEffect(() => {
    if (key == null) return
    let ignore = false

    loadRouteData(routeId)
      .then(({ route, directions }) => {
        if (!ignore) setResult({ key, route, directions, error: null })
      })
      .catch((err) => {
        if (!ignore) setResult((prev) => ({ ...prev, key, error: getErrorMessage(err) }))
      })

    return () => {
      ignore = true
    }
  }, [key, routeId])

  const isCurrent = result.key === key
  return {
    route: result.route,
    directions: result.directions,
    loading: key != null && !isCurrent,
    error: isCurrent ? result.error : null,
    reload: () => setReloadKey((k) => k + 1),
  }
}
