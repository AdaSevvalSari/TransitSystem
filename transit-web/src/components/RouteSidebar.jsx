import { DIRECTION_LABELS } from '../constants'
import { formatKilometers, pathLengthInMeters } from '../utils/geo'
import StopList from './StopList'

/** Sol panel: hat bilgisi, yön seçimi ve seçili yönün durak listesi. */
export default function RouteSidebar({ route, directions, stopCount, colors, activeDirection, onDirectionChange, onStopClick }) {
  const active = directions.find((d) => d.direction === activeDirection) ?? directions[0]

  return (
    <aside className="sidebar">
      <section className="route-card">
        <div className="route-card__top">
          <span className="route-badge" style={{ background: colors[0] }}>
            {route.code}
          </span>
          <span className={route.isActive ? 'tag tag--ok' : 'tag'}>{route.isActive ? 'Aktif' : 'Pasif'}</span>
        </div>
        <h1 className="route-card__name">{route.name}</h1>
        <div className="route-card__meta">
          {directions.length} yön · {stopCount} durak
        </div>
      </section>

      <div className="direction-tabs" role="tablist" aria-label="Yön seçimi">
        {directions.map((d) => (
          <button
            key={d.direction}
            type="button"
            role="tab"
            aria-selected={d.direction === active?.direction}
            className={d.direction === active?.direction ? 'direction-tab is-active' : 'direction-tab'}
            onClick={() => onDirectionChange(d.direction)}
          >
            <span className="dot" style={{ background: colors[d.direction] }} />
            {DIRECTION_LABELS[d.direction]}
          </button>
        ))}
      </div>

      {active && (
        <section className="direction-panel">
          <div className="direction-panel__head">
            <div className="direction-panel__name">{active.name.replace('->', '→')}</div>
            <div className="muted">
              {active.stops.length} durak · {formatKilometers(pathLengthInMeters(active.path))}
            </div>
          </div>
          <StopList stops={active.stops} color={colors[active.direction]} onStopClick={onStopClick} />
        </section>
      )}

      <p className="sidebar__hint">Bir durağa tıklayınca harita o durağa gider.</p>
    </aside>
  )
}
