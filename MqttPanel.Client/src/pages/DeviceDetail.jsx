import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ArrowLeft, Bell, Loader2, MapPin, Play, Plus, ShieldAlert, Square, Trash2 } from 'lucide-react'
import { api, auth } from '../api'
import { usePolling } from '../usePolling'
import { fmt, knownMetrics, metricInfo, metricsOf, prettyMessage, timeAgo } from '../format'
import { AlarmBadge, LiveDot, StatusBadge } from '../components/Badges'
import { MetricCard } from '../components/MetricChart'

export default function DeviceDetail() {
  const { id } = useParams()
  const navigate = useNavigate()
  const isAdmin = auth.isAdmin()

  const { data, error, reload } = usePolling(async () => {
    const [device, telemetry, rules, alarms] = await Promise.all([
      api(`/api/devices/${id}`),
      api(`/api/telemetry?deviceId=${id}`),
      api(`/api/rules?deviceId=${id}`),
      api(`/api/alarms?deviceId=${id}`),
    ])
    return { device, telemetry, rules, alarms }
  }, [id], 2000)

  // Komut gönderilince cihaz onaylayana kadar "bekleniyor" gösterilir
  const [pending, setPending] = useState(null)
  const [noAnswer, setNoAnswer] = useState(false)
  useEffect(() => {
    if (pending && data && data.device.isOn === (pending === 'on')) setPending(null)
  }, [data, pending])
  useEffect(() => {
    if (!pending) return
    const timer = setTimeout(() => { setPending(null); setNoAnswer(true) }, 10000)
    return () => clearTimeout(timer)
  }, [pending])

  if (error && !data) return <div className="card empty-state"><h3>Cihaz bulunamadı</h3><Link to="/">Cihazlara dön</Link></div>
  if (!data) return <div className="loading">Yükleniyor…</div>
  const { device, telemetry, rules, alarms } = data

  const send = async (command) => {
    setNoAnswer(false)
    setPending(command)
    await api(`/api/devices/${id}/command/${command}`, { method: 'POST' })
  }

  const remove = async () => {
    if (!confirm(`"${device.name}" silinsin mi?`)) return
    await api(`/api/devices/${id}`, { method: 'DELETE' })
    navigate('/')
  }

  const metrics = metricsOf(telemetry)
  const points = (m) => telemetry.filter((t) => t.metric === m).reverse()

  return (
    <>
      <Link to="/" className="back"><ArrowLeft size={16} /> Cihazlar</Link>

      <header className="page-head">
        <div>
          <div className="title-row">
            <h1>{device.name}</h1>
            <StatusBadge isOn={device.isOn} />
          </div>
          <p className="muted">
            <span className="serial">{device.serialNo}</span>
            <MapPin size={13} /> {device.location || '—'} · <LiveDot />
          </p>
        </div>

        <div className="actions">
          {pending ? (
            <button className="btn" disabled><Loader2 size={16} className="spin" /> Cihaz bekleniyor…</button>
          ) : device.isOn ? (
            <button className="btn" onClick={() => send('off')}><Square size={15} /> Durdur</button>
          ) : (
            <button className="btn primary" onClick={() => send('on')}><Play size={15} /> Başlat</button>
          )}
          {isAdmin && <button className="btn danger ghost" onClick={remove}><Trash2 size={16} /> Sil</button>}
        </div>
      </header>

      {noAnswer && (
        <div className="notice"><ShieldAlert size={16} /> Cihaz komuta yanıt vermedi. Cihazın açık ve bağlı olduğundan emin olun.</div>
      )}

      {metrics.length === 0 ? (
        <div className="card empty-state">
          <Play size={30} />
          <h3>Henüz ölçüm yok</h3>
          <p className="muted">Cihazı başlattığınızda ölçümler burada canlı olarak görünecek.</p>
        </div>
      ) : (
        <section className="metric-grid">
          {metrics.map((m) => <MetricCard key={m} metric={m} points={points(m)} />)}
        </section>
      )}

      <section className="two-col">
        <Rules deviceId={device.id} metrics={metrics} rules={rules} isAdmin={isAdmin} onChange={reload} />

        <div className="card">
          <div className="card-head"><h2><Bell size={16} /> Son alarmlar</h2></div>
          {alarms.length === 0 ? (
            <p className="muted small">Bu cihaz için alarm yok.</p>
          ) : (
            <ul className="alarm-list">
              {alarms.slice(0, 6).map((a) => (
                <li key={a.id}>
                  <span className="dot critical" />
                  <span>{prettyMessage(a.message)}</span>
                  <small className="muted">{timeAgo(a.createdAt)}</small>
                </li>
              ))}
            </ul>
          )}
        </div>
      </section>
    </>
  )
}

function Rules({ deviceId, metrics, rules, isAdmin, onChange }) {
  const [form, setForm] = useState({ metric: '', operator: '>', threshold: '' })

  // Seçenekler: bu cihazdan gelen metrikler (henüz ölçüm yoksa bilinen metrikler)
  const options = metrics.length > 0 ? metrics : knownMetrics
  const metric = options.includes(form.metric) ? form.metric : options[0]

  const add = async (e) => {
    e.preventDefault()
    await api('/api/rules', { method: 'POST', body: { ...form, metric, deviceId, threshold: Number(form.threshold) } })
    setForm({ ...form, threshold: '' })
    onChange()
  }

  const remove = async (id) => {
    await api(`/api/rules/${id}`, { method: 'DELETE' })
    onChange()
  }

  return (
    <div className="card">
      <div className="card-head"><h2><ShieldAlert size={16} /> Alarm kuralları</h2></div>

      {rules.length === 0 && <p className="muted small">Kural yok. Değer eşiği aştığında alarm üretmek için kural ekleyin.</p>}
      <ul className="rule-list">
        {rules.map((r) => {
          const info = metricInfo(r.metric)
          return (
            <li key={r.id} className={r.isActive ? 'active' : ''}>
              <span>{info.label}</span>
              <b className="mono">{r.operator} {fmt(r.threshold)} {info.unit}</b>
              <AlarmBadge active={r.isActive} />
              {isAdmin && <button className="icon-btn" title="Sil" onClick={() => remove(r.id)}><Trash2 size={15} /></button>}
            </li>
          )
        })}
      </ul>

      {isAdmin && (
        <form className="rule-form" onSubmit={add}>
          <select value={metric} onChange={(e) => setForm({ ...form, metric: e.target.value })}>
            {options.map((m) => <option key={m} value={m}>{metricInfo(m).label}</option>)}
          </select>
          <select value={form.operator} onChange={(e) => setForm({ ...form, operator: e.target.value })}>
            <option value=">">&gt; büyükse</option>
            <option value="<">&lt; küçükse</option>
          </select>
          <input type="number" step="any" placeholder="Eşik" required value={form.threshold}
                 onChange={(e) => setForm({ ...form, threshold: e.target.value })} />
          <button className="btn primary"><Plus size={16} /> Ekle</button>
        </form>
      )}
    </div>
  )
}
