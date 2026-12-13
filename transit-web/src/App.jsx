import { MapContainer, TileLayer } from 'react-leaflet'

export default function App() {
  return (
    <MapContainer center={[41.0, 28.65]} zoom={12} style={{ height: '100%' }}>
      <TileLayer
        url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> katkıcıları'
      />
    </MapContainer>
  )
}
