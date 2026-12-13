/** Üst bar: uygulama adı ve (birden fazla hat varsa) hat seçimi. */
export default function AppHeader({ routes, selectedRouteId, onSelectRoute }) {
  return (
    <header className="app-header">
      <div className="brand">
        <svg className="brand__icon" viewBox="0 0 32 32" aria-hidden="true">
          <rect width="32" height="32" rx="8" fill="currentColor" />
          <rect x="8" y="6" width="16" height="17" rx="3" fill="#fff" />
          <rect x="10" y="9" width="12" height="6" rx="1" fill="currentColor" />
          <circle cx="12" cy="19" r="1.6" fill="currentColor" />
          <circle cx="20" cy="19" r="1.6" fill="currentColor" />
          <rect x="10" y="23" width="3" height="3" rx="1" fill="#fff" />
          <rect x="19" y="23" width="3" height="3" rx="1" fill="#fff" />
        </svg>
        <div>
          <div className="brand__title">Toplu Taşıma Takip</div>
          <div className="brand__subtitle">Hat ve durak haritası</div>
        </div>
      </div>

      {routes.length > 1 && (
        <label className="route-select">
          <span>Hat</span>
          <select value={selectedRouteId ?? ''} onChange={(e) => onSelectRoute(Number(e.target.value))}>
            {routes.map((r) => (
              <option key={r.id} value={r.id}>
                {r.code} · {r.name}
              </option>
            ))}
          </select>
        </label>
      )}
    </header>
  )
}
