/** Seçili yöndeki duraklar, sırasıyla. Bir durağa tıklayınca haritada gösterilir. */
export default function StopList({ stops, color, onStopClick }) {
  if (stops.length === 0) {
    return <p className="muted">Bu yönde henüz durak yok.</p>
  }

  return (
    <ol className="stop-list" style={{ '--line-color': color }}>
      {stops.map((stop, index) => {
        const isTerminal = index === 0 || index === stops.length - 1
        return (
          <li key={stop.sequenceNo} className={isTerminal ? 'stop-list__item is-terminal' : 'stop-list__item'}>
            <button type="button" className="stop-list__button" onClick={() => onStopClick(stop.stopId)}>
              <span className="stop-list__seq">{stop.sequenceNo}</span>
              <span className="stop-list__text">
                <span className="stop-list__name">{stop.name}</span>
                <span className="stop-list__code">{stop.code}</span>
              </span>
            </button>
          </li>
        )
      })}
    </ol>
  )
}
