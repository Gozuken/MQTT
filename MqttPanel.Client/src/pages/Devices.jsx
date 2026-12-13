import { useState } from 'react'
import { Link } from 'react-router-dom'
import { AlertTriangle, Bell, Cpu, MapPin, Plus, Power } from 'lucide-react'
import { api, auth } from '../api'
import { usePolling } from '../usePolling'
import { fmt, metricInfo, metricsOf } from '../format'
import { AlarmBadge, LiveDot, StatusBadge } from '../components/Badges'
import { Sparkline } from '../components/MetricChart'
import Modal from '../components/Modal'

async function loadDashboard() {
  const [devices, rules, alarms] = await Promise.all([
    api('/api/devices'), api('/api/rules'), api('/api/alarms'),
  ])
  const telemetry = await Promise.all(devices.map((d) => api(`/api/telemetry?deviceId=${d.id}`)))
  return { devices, rules, alarms, telemetry }
}

export default function Devices() {
  const { data, reload } = usePolling(loadDashboard, [])
  const [adding, setAdding] = useState(false)

  if (!data) return <div className="loading">Yükleniyor…</div>
  const { devices, rules, alarms, telemetry } = data
  const inAlarm = (id) => rules.some((r) => r.deviceId === id && r.isActive)
  const lastDay = alarms.filter((a) => Date.now() - new Date(a.createdAt) < 86400000).length

  return (
    <>
      <header className="page-head">
        <div>
          <h1>Cihazlar</h1>
          <p className="muted"><LiveDot /> · 3 saniyede bir güncellenir</p>
        </div>
        {auth.isAdmin() && (
          <button className="btn primary" onClick={() => setAdding(true)}><Plus size={16} /> Yeni cihaz</button>
        )}
      </header>

      <section className="kpis">
        <Kpi icon={Cpu} label="Toplam cihaz" value={devices.length} />
        <Kpi icon={Power} label="Çalışan" value={devices.filter((d) => d.isOn).length} tone="good" />
        <Kpi icon={AlertTriangle} label="Alarmdaki cihaz" value={devices.filter((d) => inAlarm(d.id)).length}
             tone={devices.some((d) => inAlarm(d.id)) ? 'critical' : undefined} />
        <Kpi icon={Bell} label="Son 24 saat alarm" value={lastDay} />
      </section>

      {devices.length === 0 ? (
        <div className="card empty-state">
          <Cpu size={32} />
          <h3>Henüz cihaz yok</h3>
          <p className="muted">{auth.isAdmin() ? 'Seri numarasıyla ilk cihazını ekle.' : 'Yönetici cihaz eklediğinde burada görünecek.'}</p>
        </div>
      ) : (
        <section className="device-grid">
          {devices.map((d, i) => (
            <DeviceCard key={d.id} device={d} telemetry={telemetry[i]} alarm={inAlarm(d.id)} />
          ))}
        </section>
      )}

      {adding && <AddDeviceModal onClose={() => setAdding(false)} onAdded={reload} />}
    </>
  )
}

function Kpi({ icon: Icon, label, value, tone }) {
  return (
    <div className={`card kpi ${tone ?? ''}`}>
      <span className="kpi-icon"><Icon size={18} /></span>
      <div>
        <small>{label}</small>
        <b>{value}</b>
      </div>
    </div>
  )
}

function DeviceCard({ device, telemetry, alarm }) {
  const byMetric = (m) => telemetry.filter((t) => t.metric === m).reverse()
  const metrics = metricsOf(telemetry)

  return (
    <Link to={`/devices/${device.id}`} className={`card device ${alarm ? 'in-alarm' : ''} ${device.isOn ? 'on' : ''}`}>
      <div className="device-head">
        <div>
          <h3>{device.name}</h3>
          <span className="serial">{device.serialNo}</span>
        </div>
        <StatusBadge isOn={device.isOn} />
      </div>
      <p className="muted small"><MapPin size={13} /> {device.location || '—'}</p>

      <div className="device-metrics">
        {metrics.length === 0 && <span className="muted small">Henüz ölçüm yok</span>}
        {metrics.map((m) => {
          const info = metricInfo(m)
          const points = byMetric(m)
          return (
            <div key={m} className="device-metric">
              <small>{info.label}</small>
              <b>{fmt(points.at(-1).value)}<span>{info.unit}</span></b>
              <Sparkline points={points} color={info.color} />
            </div>
          )
        })}
      </div>

      {alarm && <div className="device-foot"><AlarmBadge active /></div>}
    </Link>
  )
}

function AddDeviceModal({ onClose, onAdded }) {
  const [form, setForm] = useState({ serialNo: '', name: '', location: '' })
  const [error, setError] = useState('')
  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value })

  const submit = async (e) => {
    e.preventDefault()
    try {
      await api('/api/devices', { method: 'POST', body: form })
      onAdded()
      onClose()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <Modal title="Yeni cihaz" onClose={onClose}>
      <form className="form" onSubmit={submit}>
        <label className="field">
          <span>Seri numarası</span>
          <input placeholder="SN-1001" required autoFocus value={form.serialNo} onChange={set('serialNo')} />
          <small className="muted">Cihazın üzerindeki seri numarası. Simülatör bu numarayla başlatılır.</small>
        </label>
        <label className="field">
          <span>Ad</span>
          <input placeholder="Salon sensörü" required value={form.name} onChange={set('name')} />
        </label>
        <label className="field">
          <span>Konum</span>
          <input placeholder="Ev" value={form.location} onChange={set('location')} />
        </label>
        {error && <div className="form-error">{error}</div>}
        <div className="form-actions">
          <button type="button" className="btn ghost" onClick={onClose}>Vazgeç</button>
          <button className="btn primary">Ekle</button>
        </div>
      </form>
    </Modal>
  )
}
