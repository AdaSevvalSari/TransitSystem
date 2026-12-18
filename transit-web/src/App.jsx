import { useMemo, useState } from 'react'
import './App.css'
import AppHeader from './components/AppHeader'
import MapLegend from './components/MapLegend'
import RouteMap from './components/RouteMap'
import RouteSidebar from './components/RouteSidebar'
import StatusMessage from './components/StatusMessage'
import { DEFAULT_ROUTE_COLOR, DIRECTION, RETURN_COLOR } from './constants'
import { useLiveBuses } from './hooks/useLiveBuses'
import { useRouteData } from './hooks/useRouteData'
import { useRoutes } from './hooks/useRoutes'
import { mergeStops } from './utils/stops'

export default function App() {
  const routesState = useRoutes()
  const [selectedRouteId, setSelectedRouteId] = useState(null)
  const routeId = selectedRouteId ?? routesState.routes[0]?.id ?? null

  const { route, directions, loading, error, reload } = useRouteData(routeId)
  const live = useLiveBuses(routeId)
  const [activeDirection, setActiveDirection] = useState(DIRECTION.OUTBOUND)
  const [focus, setFocus] = useState(null)

  const stops = useMemo(() => mergeStops(directions), [directions])
  const colors = useMemo(
    () => ({
      [DIRECTION.OUTBOUND]: route?.color ?? DEFAULT_ROUTE_COLOR,
      [DIRECTION.RETURN]: RETURN_COLOR,
    }),
    [route],
  )

  const handleStopClick = (stopId) => setFocus({ kind: 'stop', id: stopId, at: Date.now() })
  const handleBusClick = (busId) => setFocus({ kind: 'bus', id: busId, at: Date.now() })

  const handleSelectRoute = (id) => {
    setSelectedRouteId(id)
    setActiveDirection(DIRECTION.OUTBOUND)
    setFocus(null)
  }

  return (
    <div className="app">
      <AppHeader routes={routesState.routes} selectedRouteId={routeId} onSelectRoute={handleSelectRoute} />

      <main className="app-body">
        {route ? (
          <RouteSidebar
            route={route}
            directions={directions}
            stopCount={stops.length}
            buses={live.buses}
            colors={colors}
            activeDirection={activeDirection}
            onDirectionChange={setActiveDirection}
            onStopClick={handleStopClick}
            onBusClick={handleBusClick}
          />
        ) : (
          <aside className="sidebar" />
        )}

        <section className="map-area">
          <RouteMap
            directions={directions}
            stops={stops}
            buses={live.buses}
            colors={colors}
            activeDirection={activeDirection}
            focus={focus}
          />
          {directions.length > 0 && <MapLegend directions={directions} colors={colors} />}
          {live.error && <div className="live-error">Canlı konum alınamadı: {live.error}</div>}
          <MapOverlay routesState={routesState} loading={loading} error={error} onRetry={reload} />
        </section>
      </main>
    </div>
  )
}

// Yükleniyor / hata kartı
function MapOverlay({ routesState, loading, error, onRetry }) {
  let content = null

  if (routesState.error) {
    content = <StatusMessage type="error" title="Hatlar yüklenemedi" message={routesState.error} onRetry={routesState.reload} />
  } else if (error) {
    content = <StatusMessage type="error" title="Hat bilgisi yüklenemedi" message={error} onRetry={onRetry} />
  } else if (routesState.loading || loading) {
    content = <StatusMessage type="loading" title="Hat bilgileri yükleniyor…" />
  } else if (routesState.routes.length === 0) {
    content = <StatusMessage title="Henüz hat yok" message="Swagger üzerinden bir hat ekleyin." />
  }

  return content && <div className="map-overlay">{content}</div>
}
