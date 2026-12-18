// Backend ile aynı: 0 gidiş, 1 dönüş
export const DIRECTION = {
  OUTBOUND: 0,
  RETURN: 1,
}

export const DIRECTION_LABELS = {
  [DIRECTION.OUTBOUND]: 'Gidiş',
  [DIRECTION.RETURN]: 'Dönüş',
}

// Gidiş hattın kendi renginde, dönüş sabit renkte.
export const RETURN_COLOR = '#c2185b'
export const DEFAULT_ROUTE_COLOR = '#1976d2'
export const SHARED_STOP_COLOR = '#334155'

// İlk açılış noktası
export const INITIAL_MAP_CENTER = [41.0, 28.65]
export const INITIAL_MAP_ZOOM = 12

// Hat sığdırılırken kenar boşluğu (px); lejant sol altta olduğu için alt boşluk büyük.
export const MAP_FIT_PADDING = 48
export const MAP_FIT_PADDING_BOTTOM = 150

export const FOCUS_MIN_ZOOM = 16
export const FOCUS_FLY_SECONDS = 0.6

// Altta beyaz kenar (casing), üstte renkli çizgi; seçili olmayan yön soluk.
export const ROUTE_LINE_STYLE = {
  active: { casing: { weight: 10, opacity: 0.9 }, line: { weight: 6, opacity: 0.95 } },
  inactive: { casing: { weight: 7, opacity: 0.6 }, line: { weight: 4, opacity: 0.5 } },
}

export const API_TIMEOUT_MS = 10000

export const BUS_POLL_INTERVAL_MS = 3000

// Bundan uzun atlamada kaydırmadan direkt taşınır.
export const MAX_ANIMATED_JUMP_METERS = 500
