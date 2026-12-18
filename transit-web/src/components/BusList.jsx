import { DIRECTION_LABELS } from '../constants'
import { BUS_SVG } from '../utils/busSvg'
import { formatSpeed, formatTime } from '../utils/format'

// Otobüse tıklayınca haritada gösterilir.
export default function BusList({ buses, colors, onBusClick }) {
  if (buses.length === 0) {
    return <p className="muted">Bu hatta çalışan otobüs yok.</p>
  }

  return (
    <ul className="bus-list">
      {buses.map((bus) => (
        <li key={bus.busId}>
          <button type="button" className="bus-list__button" onClick={() => onBusClick(bus.busId)}>
            <span
              className="bus-list__icon"
              style={{ '--bus-color': colors[bus.direction] }}
              dangerouslySetInnerHTML={{ __html: BUS_SVG }}
            />
            <span className="bus-list__text">
              <span className="bus-list__plate">{bus.plate}</span>
              <span className="bus-list__meta">
                {DIRECTION_LABELS[bus.direction]} · {formatSpeed(bus.speedKmh)}
              </span>
            </span>
            <span className="bus-list__time">{formatTime(bus.recordedAt)}</span>
          </button>
        </li>
      ))}
    </ul>
  )
}
