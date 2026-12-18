export const BUS_ICON_SIZE = 34

// Üstten görünüm, önü yukarı (kuzey) bakar. Renk --bus-color ile verilir.
export const BUS_SVG = `
  <svg viewBox="0 0 34 34" width="${BUS_ICON_SIZE}" height="${BUS_ICON_SIZE}" aria-hidden="true">
    <rect x="7.5" y="6" width="3" height="3" rx="1" style="fill: var(--bus-color)" />
    <rect x="23.5" y="6" width="3" height="3" rx="1" style="fill: var(--bus-color)" />
    <rect x="10" y="2" width="14" height="30" rx="3.5" style="fill: var(--bus-color)" stroke="#ffffff" stroke-width="2" />
    <rect x="12" y="4.5" width="10" height="5" rx="1.5" fill="#ffffff" />
    <rect x="12" y="12" width="1.6" height="13" rx="0.8" fill="#ffffff" opacity="0.6" />
    <rect x="20.4" y="12" width="1.6" height="13" rx="0.8" fill="#ffffff" opacity="0.6" />
    <rect x="13.5" y="27.5" width="7" height="2" rx="1" fill="#ffffff" opacity="0.7" />
  </svg>`
