import { useEffect, useRef, useState } from 'react'
import L from 'leaflet'
import { Marker, Popup, Tooltip } from 'react-leaflet'
import { BUS_ICON_SIZE, BUS_SVG } from '../utils/busSvg'
import { formatSpeed, formatTime } from '../utils/format'
import { BUS_POLL_INTERVAL_MS, DIRECTION_LABELS, MAX_ANIMATED_JUMP_METERS } from '../constants'

const busIcon = L.divIcon({
  className: 'bus-marker',
  html: `<div class="bus-marker__body">${BUS_SVG}</div>`,
  iconSize: [BUS_ICON_SIZE, BUS_ICON_SIZE],
  iconAnchor: [BUS_ICON_SIZE / 2, BUS_ICON_SIZE / 2],
  popupAnchor: [0, -BUS_ICON_SIZE / 2],
})

// Harita popup açılırken bir kez kayar, otobüs ilerledikçe kaymaz.
const popupEvents = {
  popupopen: (e) => {
    e.popup.options.autoPan = false
  },
  popupclose: (e) => {
    e.popup.options.autoPan = true
  },
}

export default function BusMarker({ bus, color, markerRefs }) {
  const markerRef = useRef(null)
  const rotationRef = useRef(null)
  const [initialPosition] = useState(() => [bus.latitude, bus.longitude])

  // Listeden tıklanınca bulunabilsin.
  useEffect(() => {
    const refs = markerRefs.current
    refs.set(bus.busId, markerRef.current)
    return () => refs.delete(bus.busId)
  }, [markerRefs, bus.busId])

  // Yeni konuma 3 sn boyunca kayar.
  useEffect(() => {
    const marker = markerRef.current
    if (!marker) return

    const from = marker.getLatLng()
    const to = L.latLng(bus.latitude, bus.longitude)
    if (from.distanceTo(to) > MAX_ANIMATED_JUMP_METERS) {
      marker.setLatLng(to)
      return
    }

    let frame
    const start = performance.now()
    const step = (now) => {
      const t = Math.min((now - start) / BUS_POLL_INTERVAL_MS, 1)
      marker.setLatLng([from.lat + (to.lat - from.lat) * t, from.lng + (to.lng - from.lng) * t])
      if (t < 1) frame = requestAnimationFrame(step)
    }
    frame = requestAnimationFrame(step)

    return () => cancelAnimationFrame(frame)
  }, [bus.latitude, bus.longitude])

  // Yön değişince sadece renk değişir, ikon baştan kurulmaz.
  useEffect(() => {
    markerRef.current?.getElement()?.style.setProperty('--bus-color', color)
  }, [color])

  // En kısa yoldan döner (350° -> 10° arası 20°).
  useEffect(() => {
    const body = markerRef.current?.getElement()?.querySelector('.bus-marker__body')
    if (!body || bus.heading == null) return

    const previous = rotationRef.current ?? bus.heading
    const delta = ((bus.heading - previous + 540) % 360) - 180
    rotationRef.current = previous + delta
    body.style.transform = `rotate(${rotationRef.current}deg)`
  }, [bus.heading])

  return (
    <Marker ref={markerRef} position={initialPosition} icon={busIcon} eventHandlers={popupEvents}>
      <Tooltip direction="top" offset={[0, -BUS_ICON_SIZE / 2]}>
        {bus.plate}
      </Tooltip>
      <Popup>
        <div className="bus-popup">
          <div className="bus-popup__plate">{bus.plate}</div>
          <div className="bus-popup__route">
            {bus.routeCode} · {DIRECTION_LABELS[bus.direction]}
          </div>
          <dl className="bus-popup__info">
            <dt>Hız</dt>
            <dd>{formatSpeed(bus.speedKmh)}</dd>
            <dt>Son güncelleme</dt>
            <dd>{formatTime(bus.recordedAt)}</dd>
          </dl>
        </div>
      </Popup>
    </Marker>
  )
}
