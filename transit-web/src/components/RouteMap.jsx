import { memo, useEffect, useRef } from 'react'
import { CircleMarker, MapContainer, Polyline, Popup, TileLayer, Tooltip, useMap } from 'react-leaflet'
import BusMarker from './BusMarker'
import {
  DIRECTION_LABELS,
  FOCUS_FLY_SECONDS,
  FOCUS_MIN_ZOOM,
  INITIAL_MAP_CENTER,
  INITIAL_MAP_ZOOM,
  MAP_FIT_PADDING,
  MAP_FIT_PADDING_BOTTOM,
  ROUTE_LINE_STYLE,
  SHARED_STOP_COLOR,
} from '../constants'

const toLatLng = (point) => [point.latitude, point.longitude]

// Veri gelince hattın tamamına yakınlaşır.
function FitToRoute({ directions }) {
  const map = useMap()

  useEffect(() => {
    const points = directions.flatMap((d) => d.path.map(toLatLng))
    if (points.length > 0) {
      map.fitBounds(points, {
        paddingTopLeft: [MAP_FIT_PADDING, MAP_FIT_PADDING],
        paddingBottomRight: [MAP_FIT_PADDING, MAP_FIT_PADDING_BOTTOM],
      })
    }
  }, [directions, map])

  return null
}

// Seçilen durağa ya da otobüse gidip popup'ını açar.
function FocusOnMarker({ focus, stopRefs, busRefs }) {
  const map = useMap()

  useEffect(() => {
    if (!focus) return
    const refs = focus.kind === 'bus' ? busRefs : stopRefs
    const marker = refs.current.get(focus.id)
    if (!marker) return

    map.once('moveend', () => marker.openPopup())
    map.flyTo(marker.getLatLng(), Math.max(map.getZoom(), FOCUS_MIN_ZOOM), { duration: FOCUS_FLY_SECONDS })
  }, [focus, map, stopRefs, busRefs])

  return null
}

// Seçili yön öne çıkar, diğeri soluk.
export default function RouteMap({ directions, stops, buses, colors, activeDirection, focus }) {
  const stopRefs = useRef(new Map())
  const busRefs = useRef(new Map())

  return (
    <MapContainer center={INITIAL_MAP_CENTER} zoom={INITIAL_MAP_ZOOM} className="map" zoomControl>
      <TileLayer
        url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> katkıcıları'
      />

      <RouteLayers
        directions={directions}
        stops={stops}
        colors={colors}
        activeDirection={activeDirection}
        markerRefs={stopRefs}
      />

      {buses.map((bus) => (
        <BusMarker key={bus.busId} bus={bus} color={colors[bus.direction]} markerRefs={busRefs} />
      ))}

      <FitToRoute directions={directions} />
      <FocusOnMarker focus={focus} stopRefs={stopRefs} busRefs={busRefs} />
    </MapContainer>
  )
}

// Otobüs konumu değişince yeniden çizilmez.
const RouteLayers = memo(function RouteLayers({ directions, stops, colors, activeDirection, markerRefs }) {
  // Seçili yön en son çizilir, üstte kalsın.
  const orderedDirections = [...directions].sort(
    (a, b) => (a.direction === activeDirection) - (b.direction === activeDirection),
  )

  return (
    <>
      {orderedDirections.map((d) => {
        const isActive = d.direction === activeDirection
        const positions = d.path.map(toLatLng)
        return (
          <FragmentLine
            key={`${d.direction}-${isActive}`}
            positions={positions}
            color={colors[d.direction]}
            isActive={isActive}
          />
        )
      })}

      {stops.map((stop) => {
        const isShared = stop.visits.length > 1
        const inActiveDirection = stop.visits.some((v) => v.direction === activeDirection)
        const color = isShared ? SHARED_STOP_COLOR : colors[stop.visits[0].direction]

        return (
          <CircleMarker
            key={stop.stopId}
            ref={(marker) => {
              if (marker) markerRefs.current.set(stop.stopId, marker)
              else markerRefs.current.delete(stop.stopId)
            }}
            center={[stop.latitude, stop.longitude]}
            radius={isShared ? 8 : 6}
            pathOptions={{
              color,
              weight: 3,
              fillColor: '#ffffff',
              fillOpacity: 1,
              opacity: inActiveDirection ? 1 : 0.45,
            }}
          >
            <Tooltip direction="top" offset={[0, -8]}>
              {stop.name}
            </Tooltip>
            <Popup>
              <div className="stop-popup">
                <div className="stop-popup__name">{stop.name}</div>
                <div className="stop-popup__code">Durak kodu: {stop.code}</div>
                <ul className="stop-popup__visits">
                  {[...stop.visits]
                    .sort((a, b) => a.direction - b.direction)
                    .map((v) => (
                      <li key={v.direction}>
                        <span className="dot" style={{ background: colors[v.direction] }} />
                        {DIRECTION_LABELS[v.direction]} · <strong>{v.sequenceNo}.</strong> durak
                      </li>
                    ))}
                </ul>
              </div>
            </Popup>
          </CircleMarker>
        )
      })}
    </>
  )
})

function FragmentLine({ positions, color, isActive }) {
  const style = isActive ? ROUTE_LINE_STYLE.active : ROUTE_LINE_STYLE.inactive

  return (
    <>
      <Polyline
        positions={positions}
        interactive={false}
        pathOptions={{ color: '#ffffff', ...style.casing }}
      />
      <Polyline
        positions={positions}
        interactive={false}
        pathOptions={{ color, ...style.line }}
      />
    </>
  )
}
