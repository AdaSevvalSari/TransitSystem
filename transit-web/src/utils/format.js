export const formatTime = (iso) => new Date(iso).toLocaleTimeString('tr-TR')

export const formatSpeed = (speedKmh) => (speedKmh == null ? '-' : `${Math.round(speedKmh)} km/s`)
