import { useEffect, useState } from 'react'
import { getRoutes } from '../api/routeApi'
import { getErrorMessage } from '../api/client'

/** Hat listesini yükler. reload() ile tekrar denenebilir. */
export function useRoutes() {
  const [reloadKey, setReloadKey] = useState(0)
  const [result, setResult] = useState({ key: null, routes: [], error: null })

  useEffect(() => {
    let ignore = false // bileşen kapanırsa ya da yeni istek başlarsa eski cevap yok sayılır

    getRoutes()
      .then((routes) => {
        if (!ignore) setResult({ key: reloadKey, routes, error: null })
      })
      .catch((err) => {
        if (!ignore) setResult({ key: reloadKey, routes: [], error: getErrorMessage(err) })
      })

    return () => {
      ignore = true
    }
  }, [reloadKey])

  const isCurrent = result.key === reloadKey
  return {
    routes: result.routes,
    loading: !isCurrent,
    error: isCurrent ? result.error : null,
    reload: () => setReloadKey((k) => k + 1),
  }
}
