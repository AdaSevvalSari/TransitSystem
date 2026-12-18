import { DIRECTION_LABELS, SHARED_STOP_COLOR } from '../constants'
import { BUS_SVG } from '../utils/busSvg'

export default function MapLegend({ directions, colors }) {
  return (
    <div className="map-legend">
      {directions.map((d) => (
        <div key={d.direction} className="map-legend__row">
          <span className="map-legend__line" style={{ background: colors[d.direction] }} />
          {DIRECTION_LABELS[d.direction]}
        </div>
      ))}
      <div className="map-legend__row">
        <span className="map-legend__stop" style={{ borderColor: SHARED_STOP_COLOR }} />
        Ortak durak
      </div>
      <div className="map-legend__row">
        <span className="map-legend__bus" dangerouslySetInnerHTML={{ __html: BUS_SVG }} />
        Otobüs (gittiği yöne bakar)
      </div>
    </div>
  )
}
