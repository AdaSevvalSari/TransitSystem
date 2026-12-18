import { DIRECTION_LABELS } from '../constants'
import { formatKilometers, pathLengthInMeters } from '../utils/geo'
import BusList from './BusList'
import StopList from './StopList'

export default function RouteSidebar({
  route,
  directions,
  stopCount,
  buses,
  colors,
  activeDirection,
  onDirectionChange,
  onStopClick,
  onBusClick,
}) {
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

      <section>
        <div className="section-title">Otobüsler ({buses.length})</div>
        <BusList buses={buses} colors={colors} onBusClick={onBusClick} />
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

      <p className="sidebar__hint">Bir otobüse ya da durağa tıklayınca harita oraya gider.</p>
    </aside>
  )
}
