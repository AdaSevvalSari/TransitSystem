/**
 * İki yönün durak listelerini tek listede birleştirir. Ortak duraklar (iki yönde de geçenler)
 * haritada tek işaretle gösterilir; popup'ta her yöndeki sıra numarası yazar.
 *
 * Dönen kayıt: { stopId, code, name, latitude, longitude, visits: [{ direction, sequenceNo }] }
 */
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
