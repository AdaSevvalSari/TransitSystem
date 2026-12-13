// Yön değerleri backend ile aynı: 0 = gidiş, 1 = dönüş
export const DIRECTION = {
  OUTBOUND: 0,
  RETURN: 1,
}

export const DIRECTION_LABELS = {
  [DIRECTION.OUTBOUND]: 'Gidiş',
  [DIRECTION.RETURN]: 'Dönüş',
}

// Gidiş çizgisi hattın kendi rengiyle (routes.color) çizilir; dönüş için sabit renk.
export const RETURN_COLOR = '#c2185b'
export const DEFAULT_ROUTE_COLOR = '#1976d2'
export const SHARED_STOP_COLOR = '#334155'

// Haritanın ilk açılış noktası (veri gelince hatta yakınlaşır)
export const INITIAL_MAP_CENTER = [41.0, 28.65]
export const INITIAL_MAP_ZOOM = 12
