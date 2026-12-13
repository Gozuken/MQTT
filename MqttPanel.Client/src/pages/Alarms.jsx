import { useState } from 'react'
import { Link } from 'react-router-dom'
import { BellOff } from 'lucide-react'
import { api } from '../api'
import { usePolling } from '../usePolling'
import { dateTime, prettyMessage, timeAgo } from '../format'
import { LiveDot } from '../components/Badges'

export default function Alarms() {
  const [deviceId, setDeviceId] = useState('')
  const { data } = usePolling(async () => {
    const [alarms, devices] = await Promise.all([api('/api/alarms'), api('/api/devices')])
    return { alarms, devices }
  }, [], 5000)

  if (!data) return <div className="loading">Yükleniyor…</div>
  const names = Object.fromEntries(data.devices.map((d) => [d.id, d.name]))
  const alarms = data.alarms.filter((a) => !deviceId || a.deviceId === Number(deviceId))

  return (
    <>
      <header className="page-head">
        <div>
          <h1>Alarmlar</h1>
          <p className="muted"><LiveDot /> · {alarms.length} kayıt</p>
        </div>
        <select className="filter" value={deviceId} onChange={(e) => setDeviceId(e.target.value)}>
          <option value="">Tüm cihazlar</option>
          {data.devices.map((d) => <option key={d.id} value={d.id}>{d.name}</option>)}
        </select>
      </header>

      <div className="card table-card">
        {alarms.length === 0 ? (
          <div className="empty-state"><BellOff size={30} /><h3>Alarm yok</h3><p className="muted">Her şey yolunda.</p></div>
        ) : (
          <table>
            <thead>
              <tr><th>Zaman</th><th>Cihaz</th><th>Olay</th></tr>
            </thead>
            <tbody>
              {alarms.map((a) => (
                <tr key={a.id}>
                  <td><span title={dateTime(a.createdAt)}>{timeAgo(a.createdAt)}</span></td>
                  <td>{names[a.deviceId]
                    ? <Link to={`/devices/${a.deviceId}`}>{names[a.deviceId]}</Link>
                    : <span className="muted">Silinmiş cihaz</span>}</td>
                  <td><span className="dot critical" /> {prettyMessage(a.message)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </>
  )
}
