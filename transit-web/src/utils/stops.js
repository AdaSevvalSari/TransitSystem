// Ortak duraklar tek işaret olur; visits her yöndeki sırayı tutar.
export function mergeStops(directions) {
  const byId = new Map()

  for (const direction of directions) {
    for (const stop of direction.stops) {
      if (!byId.has(stop.stopId)) {
        byId.set(stop.stopId, {
          stopId: stop.stopId,
          code: stop.code,
          name: stop.name,
          latitude: stop.latitude,
          longitude: stop.longitude,
          visits: [],
        })
      }
      byId.get(stop.stopId).visits.push({ direction: direction.direction, sequenceNo: stop.sequenceNo })
    }
  }

  return [...byId.values()]
}
