const EARTH_RADIUS_METERS = 6371000

const toRadians = (degrees) => (degrees * Math.PI) / 180

/** İki nokta arası mesafe (metre), Haversine formülü. */
export function distanceInMeters(a, b) {
  const dLat = toRadians(b.latitude - a.latitude)
  const dLon = toRadians(b.longitude - a.longitude)
  const h =
    Math.sin(dLat / 2) ** 2 +
    Math.cos(toRadians(a.latitude)) * Math.cos(toRadians(b.latitude)) * Math.sin(dLon / 2) ** 2
  return 2 * EARTH_RADIUS_METERS * Math.asin(Math.sqrt(h))
}

/** Güzergâh noktalarının toplam uzunluğu (metre). */
export function pathLengthInMeters(points) {
  let total = 0
  for (let i = 1; i < points.length; i++) {
    total += distanceInMeters(points[i - 1], points[i])
  }
  return total
}

export function formatKilometers(meters) {
  return `${(meters / 1000).toLocaleString('tr-TR', { maximumFractionDigits: 1 })} km`
}
