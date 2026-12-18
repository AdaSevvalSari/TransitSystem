import { useEffect, useState } from 'react'
import { getLiveBuses } from '../api/busApi'
import { getErrorMessage } from '../api/client'
import { BUS_POLL_INTERVAL_MS } from '../constants'

// Cevap gelince bir sonraki istek planlanır, istekler üst üste binmez.
export function useLiveBuses(routeId) {
  const [result, setResult] = useState({ routeId: null, buses: [], error: null })

  useEffect(() => {
    if (routeId == null) return
    let ignore = false
    let timer
    let nextAt = performance.now()

    async function poll() {
      try {
        const buses = await getLiveBuses(routeId)
        if (!ignore) setResult({ routeId, buses, error: null })
      } catch (err) {
        // Hata olursa otobüsler son konumda kalır.
        if (!ignore) {
          setResult((prev) => ({
            routeId,
            buses: prev.routeId === routeId ? prev.buses : [],
            error: getErrorMessage(err),
          }))
        }
      }
      if (ignore) return

      // Aralık cevap süresine göre kısalır, simülasyonun 3 sn'sinden kaymaz.
      nextAt += BUS_POLL_INTERVAL_MS
      const now = performance.now()
      if (nextAt < now) nextAt = now
      timer = setTimeout(poll, nextAt - now)
    }

    poll()

    return () => {
      ignore = true
      clearTimeout(timer)
    }
  }, [routeId])

  const isCurrent = result.routeId === routeId
  return {
    buses: isCurrent ? result.buses : [],
    error: isCurrent ? result.error : null,
  }
}
