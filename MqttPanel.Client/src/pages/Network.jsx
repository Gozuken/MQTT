import { useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Activity, AlertTriangle, Cpu, Database, Monitor, Radio, RotateCcw, Server } from 'lucide-react'
import { api } from '../api'
import { usePolling } from '../usePolling'
import { fmt, metricInfo, metricsOf, timeAgo } from '../format'
import { LiveDot } from '../components/Badges'

// Canlı servis haritası: cihazlar → Mosquitto → API → PostgreSQL / React panel
const W = 1400
const H = 760
const NODE_W = 250
const NODE_H = 84
const COL = { devices: 180, broker: 560, api: 945, right: 1250 }
const MID = H / 2 + 10
const BROKER_DEF = { x: COL.broker, y: MID }
const API_DEF = { x: COL.api, y: MID }
const DB_DEF = { x: COL.right, y: MID - 150 }
const PANEL_DEF = { x: COL.right, y: MID + 150 }

async function loadNetwork() {
  const [devices, rules] = await Promise.all([api('/api/devices'), api('/api/rules')])
  const telemetry = await Promise.all(devices.map((d) => api(`/api/telemetry?deviceId=${d.id}`)))
  return { devices, rules, telemetry }
}

function positions(n) {
  const gap = n <= 6 ? 120 : (H - 140) / Math.max(n - 1, 1)
  return Array.from({ length: n }, (_, i) => ({ x: COL.devices, y: MID + (i - (n - 1) / 2) * gap }))
}

const curve = (sx, sy, ex, ey) => {
  const k = (ex - sx) * 0.5
  return `M ${sx} ${sy} C ${sx + k} ${sy}, ${ex - k} ${ey}, ${ex} ${ey}`
}
// İki kutuyu birbirine bakan yan kenarlarından bağla (kutular sürüklenince yön değişebilir)
const link = (a, b, dy = 0) => {
  const dir = b.x >= a.x ? 1 : -1
  return curve(a.x + (dir * NODE_W) / 2, a.y + dy, b.x - (dir * NODE_W) / 2, b.y)
}
const mid = (a, b) => ({ x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 })
const clamp = (v, lo, hi) => Math.min(hi, Math.max(lo, v))
const trunc = (s, n) => (s.length > n ? s.slice(0, n - 1) + '…' : s)

// Bağlantı hattı: yön oku, akış animasyonu, trafiğe göre kalınlık (Kiali / Grafana node graph tarzı)
function Edge({ d, state, width, dim }) {
  const live = state === 'on' || state === 'alarm'
  return (
    <g className={`edge ${state}${dim ? ' dim' : ''}`}>
      <path d={d} className="ln" style={{ strokeWidth: width }} markerEnd={`url(#arr-${state})`} />
      {live && <path d={d} className="flow" style={{ strokeWidth: width + 0.5 }} />}
    </g>
  )
}

function EdgeLabel({ x, y, text, state, dim }) {
  const w = text.length * 6.5 + 18
  return (
    <g className={`elabel ${state}${dim ? ' dim' : ''}`} transform={`translate(${x - w / 2}, ${y - 11})`}>
      <rect width={w} height="22" rx="11" />
      <text x={w / 2} y="15" textAnchor="middle">{text}</text>
    </g>
  )
}

function Node({ x, y, icon: Icon, title, meta, status, state = 'idle', onClick, onDrag, onHover, dim, tip }) {
  return (
    <g className={`nd ${onClick ? 'click' : ''}${dim ? ' dim' : ''}`} transform={`translate(${x - NODE_W / 2}, ${y - NODE_H / 2})`}
       onClick={onClick} onPointerDown={onDrag}
       onPointerEnter={() => onHover?.(true)} onPointerLeave={() => onHover?.(false)}>
      {tip && <title>{tip}</title>}
      <rect width={NODE_W} height={NODE_H} rx="10" className={`nd-box ${state}`} />
      <Icon x="16" y="17" size={18} className="nd-icon" />
      <text x="44" y="31" className="nd-title">{title}</text>
      <text x="44" y="51" className="nd-meta">{meta}</text>
      {status && <circle cx="48" cy="67" r="3.5" className={`nd-dot ${state}`} />}
      {status && <text x="58" y="71" className="nd-status">{status}</text>}
    </g>
  )
}

const LAYOUT_KEY = 'net-layout'

export default function Network() {
  const navigate = useNavigate()
  const { data } = usePolling(loadNetwork, [])

  // Sürükle-bırak: kullanıcının taşıdığı kutuların yeri, tarayıcıda saklanır
  const svgRef = useRef(null)
  const dragging = useRef(null)
  const justDragged = useRef(false)
  const [layout, setLayout] = useState(() => {
    try { return JSON.parse(localStorage.getItem(LAYOUT_KEY) ?? '{}') } catch { return {} }
  })
  useEffect(() => {
    try { localStorage.setItem(LAYOUT_KEY, JSON.stringify(layout)) } catch { /* depolama yoksa sadece bu oturumda */ }
  }, [layout])

  const [hover, setHover] = useState(null)
  if (!data) return <div className="loading">Yükleniyor…</div>

  const at = (key, def) => ({ ...def, ...layout[key] })
  const toSvg = (e) => {
    const svg = svgRef.current
    const pt = svg.createSVGPoint()
    pt.x = e.clientX
    pt.y = e.clientY
    return pt.matrixTransform(svg.getScreenCTM().inverse())
  }
  const startDrag = (key, p) => (e) => {
    if (e.button !== 0) return
    const s = toSvg(e)
    dragging.current = { key, dx: s.x - p.x, dy: s.y - p.y, sx: s.x, sy: s.y, moved: false }
    const move = (ev) => {
      const d = dragging.current
      const q = toSvg(ev)
      if (!d.moved && Math.hypot(q.x - d.sx, q.y - d.sy) < 4) return
      d.moved = true
      setLayout((l) => ({
        ...l,
        [d.key]: {
          x: clamp(q.x - d.dx, NODE_W / 2 + 8, W - NODE_W / 2 - 8),
          y: clamp(q.y - d.dy, NODE_H / 2 + 66, H - NODE_H / 2 - 8),
        },
      }))
    }
    const up = () => {
      justDragged.current = dragging.current?.moved ?? false
      dragging.current = null
      window.removeEventListener('pointermove', move)
      window.removeEventListener('pointerup', up)
    }
    window.addEventListener('pointermove', move)
    window.addEventListener('pointerup', up)
  }

  const { devices, rules, telemetry } = data
  const now = Date.now()
  const pos = positions(devices.length)
  const BROKER = at('broker', BROKER_DEF)
  const API_NODE = at('api', API_DEF)
  const DB = at('db', DB_DEF)
  const PANEL = at('panel', PANEL_DEF)

  const nodes = devices.map((d, i) => {
    const t = telemetry[i]
    const lastAt = t[0]?.createdAt
    const flowing = Boolean(d.isOn && lastAt && now - new Date(lastAt) < 10000)
    const alarm = rules.some((r) => r.deviceId === d.id && r.isActive)
    const values = metricsOf(t).slice(0, 2).map((m) => {
      const info = metricInfo(m)
      return `${fmt(t.find((x) => x.metric === m).value)}${info.unit ? ' ' + info.unit : ''}`
    })
    const rate = new Set(t.filter((x) => now - new Date(x.createdAt) < 60000).map((x) => x.createdAt.slice(0, 19))).size
    const state = alarm ? 'alarm' : d.isOn ? 'on' : 'off'
    const status = alarm ? 'Alarm' : d.isOn ? 'Çalışıyor' : 'Durdu'
    return { d, ...at(`dev-${d.id}`, pos[i]), lastAt, flowing, alarm, state, status, values, rate }
  })

  // Son 60 sn'deki mesaj sayısı (bir mesajın metrikleri aynı saniyede kaydedilir)
  const perMinute = new Set(
    telemetry.flat().filter((t) => now - new Date(t.createdAt) < 60000)
      .map((t) => `${t.deviceId}-${t.createdAt.slice(0, 19)}`)
  ).size
  const anyFlow = nodes.some((n) => n.flowing)
  const lastAny = nodes.map((n) => n.lastAt).filter(Boolean).sort().at(-1)

  const rowsPerMinute = telemetry.flat().filter((t) => now - new Date(t.createdAt) < 60000).length
  const width = (rate) => 1.5 + Math.min(rate, 60) / 30 // trafik arttıkça hat kalınlaşır

  // Tüm bağlantılar tek listede: çizim, etiket ve üzerine gelince vurgulama buradan
  const edges = [
    ...nodes.map((n) => ({
      id: `dev-${n.d.id}`, from: `dev-${n.d.id}`, to: 'broker', a: n, b: BROKER,
      state: n.flowing ? (n.alarm ? 'alarm' : 'on') : n.d.isOn ? 'idle' : 'off',
      label: n.flowing ? `${n.rate} msg/dk` : null, width: width(n.flowing ? n.rate * 3 : 0),
    })),
    { id: 'mqtt', from: 'broker', to: 'api', a: BROKER, b: API_NODE, state: anyFlow ? 'on' : 'idle',
      label: anyFlow ? `MQTT · ${perMinute} msg/dk` : null, width: width(perMinute) },
    { id: 'db', from: 'api', to: 'db', a: API_NODE, b: DB, dy: -12, state: anyFlow ? 'on' : 'idle',
      label: anyFlow ? `EF Core · ${rowsPerMinute} kayıt/dk` : null, width: width(rowsPerMinute) },
    { id: 'http', from: 'panel', to: 'api', a: PANEL, b: API_NODE, state: 'on',
      label: 'HTTP + JWT · 3 sn', width: width(20) },
  ].map((e) => {
    const m = mid({ x: e.a.x, y: e.a.y + (e.dy ?? 0) }, e.b)
    // Etiket iki kutu arasına sığmıyorsa hattın üstüne al
    const gap = Math.abs(e.b.x - e.a.x) - NODE_W
    const sideBySide = Math.abs(e.b.y - (e.a.y + (e.dy ?? 0))) < NODE_H + 30
    if (e.label && sideBySide && gap < e.label.length * 6.5 + 30) m.y -= 26
    return { ...e, d: link(e.a, e.b, e.dy ?? 0), m }
  })

  const near = new Set(hover ? edges.filter((e) => e.from === hover || e.to === hover).flatMap((e) => [e.from, e.to]) : [])
  const dimEdge = (e) => hover && e.from !== hover && e.to !== hover
  const dimNode = (key) => hover && !near.has(key)
  const hoverProps = (key) => ({ onHover: (on) => !dragging.current && setHover(on ? key : null), dim: dimNode(key) })

  const links = [
    ...nodes.map((n) => ({
      key: n.d.id, from: n.d.name, to: 'Mosquitto', proto: `MQTT · devices/${n.d.serialNo}/#`,
      state: n.flowing ? (n.alarm ? 'alarm' : 'on') : n.d.isOn ? 'idle' : 'off',
      label: n.flowing ? (n.alarm ? 'Veri akıyor · alarm' : 'Veri akıyor') : n.d.isOn ? 'Bağlı · veri yok' : 'Durdu',
      last: n.lastAt,
    })),
    { key: 'b', from: 'Mosquitto', to: 'MqttPanel.Api', proto: 'MQTT · devices/+/telemetry, status',
      state: anyFlow ? 'on' : 'idle', label: anyFlow ? 'Veri akıyor' : 'Boşta', last: lastAny },
    { key: 'd', from: 'MqttPanel.Api', to: 'PostgreSQL', proto: 'EF Core · Npgsql',
      state: anyFlow ? 'on' : 'idle', label: anyFlow ? 'Yazılıyor' : 'Boşta', last: lastAny },
    { key: 'p', from: 'React panel', to: 'MqttPanel.Api', proto: 'HTTP · JWT Bearer',
      state: 'on', label: 'Her 3 sn sorgu', last: null },
  ]

  return (
    <>
      <header className="page-head">
        <div>
          <h1>Ağ haritası</h1>
          <p className="muted"><LiveDot /></p>
        </div>
        <div className="head-right">
        {Object.keys(layout).length > 0 && (
          <button className="btn ghost" onClick={() => setLayout({})}><RotateCcw size={15} /> Düzeni sıfırla</button>
        )}
        <div className="legend">
          <span><i className="lg-dot on" /> Çalışıyor</span>
          <span><i className="lg-dot off" /> Durdu</span>
          <span><i className="lg-dot alarm" /> Alarm</span>
          <span><i className="lg-line" /> Veri akışı</span>
        </div>
        </div>
      </header>

      <section className="kpis" style={{ gridTemplateColumns: 'repeat(3, minmax(0, 1fr))' }}>
        <Stat icon={Cpu} label="Çalışan cihaz" value={`${devices.filter((d) => d.isOn).length} / ${devices.length}`} />
        <Stat icon={Activity} label="Mesaj / dakika" value={perMinute} />
        <Stat icon={AlertTriangle} label="Alarmdaki cihaz" value={nodes.filter((n) => n.alarm).length} />
      </section>

      <div className="card net-wrap">
        <svg ref={svgRef} className="net-svg" viewBox={`0 0 ${W} ${H}`} role="img"
             aria-label="Cihazlar, MQTT broker, API, veritabanı ve panel arasındaki bağlantılar">

          <defs>
            {[['on', '#58a6ff'], ['alarm', '#f85149'], ['idle', '#4b5563'], ['off', '#3a414b']].map(([k, c]) => (
              <marker key={k} id={`arr-${k}`} viewBox="0 0 10 10" refX="9" refY="5" markerWidth="9" markerHeight="9"
                      markerUnits="userSpaceOnUse" orient="auto">
                <path d="M 0 1 L 9 5 L 0 9 z" fill={c} />
              </marker>
            ))}
          </defs>

          {edges.map((e) => <Edge key={e.id} d={e.d} state={e.state} width={e.width} dim={dimEdge(e)} />)}
          {edges.filter((e) => e.label).map((e) => (
            <EdgeLabel key={`l-${e.id}`} x={e.m.x} y={e.m.y} text={e.label} state={e.state} dim={dimEdge(e)} />
          ))}

          <Node {...BROKER} icon={Radio} title="Mosquitto" meta="MQTT broker · :1883"
                state={anyFlow ? 'on' : 'idle'} onDrag={startDrag('broker', BROKER)} {...hoverProps('broker')} />
          <Node {...API_NODE} icon={Server} title="MqttPanel.Api" meta="ASP.NET Core · :5100"
                state="on" onDrag={startDrag('api', API_NODE)} {...hoverProps('api')} />
          <Node {...DB} icon={Database} title="PostgreSQL" meta="mqttpanel_v2" state="on" onDrag={startDrag('db', DB)} {...hoverProps('db')} />
          <Node {...PANEL} icon={Monitor} title="React panel" meta="Vite · :5200" state="on" onDrag={startDrag('panel', PANEL)} {...hoverProps('panel')} />

          {nodes.map((n) => (
            <Node key={n.d.id} x={n.x} y={n.y} icon={Cpu} state={n.state}
                  title={trunc(n.d.name, 22)} meta={trunc(n.d.serialNo, 24)}
                  status={n.d.isOn && n.values.length ? `${n.status} · ${n.values.join(' · ')}` : n.status}
                  onDrag={startDrag(`dev-${n.d.id}`, n)} {...hoverProps(`dev-${n.d.id}`)}
                  onClick={() => { if (!justDragged.current) navigate(`/devices/${n.d.id}`) }}
                  tip={`${n.d.name} (${n.d.serialNo})\nSon mesaj: ${n.lastAt ? timeAgo(n.lastAt) : 'yok'}`} />
          ))}

          {devices.length === 0 && (
            <text x={COL.devices} y={MID} className="nd-meta" textAnchor="middle">Henüz cihaz yok</text>
          )}
        </svg>
      </div>

      <div className="card table-card net-table">
        <table>
          <thead>
            <tr><th>Bağlantı</th><th>Protokol</th><th>Durum</th><th>Son mesaj</th></tr>
          </thead>
          <tbody>
            {links.map((l) => (
              <tr key={l.key}>
                <td>{l.from} <span className="muted">→</span> {l.to}</td>
                <td className="mono small">{l.proto}</td>
                <td><span className="st"><i className={`lg-dot ${l.state}`} />{l.label}</span></td>
                <td className="muted">{l.last ? timeAgo(l.last) : '—'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  )
}

function Stat({ icon: Icon, label, value }) {
  return (
    <div className="card kpi">
      <span className="kpi-icon"><Icon size={18} /></span>
      <div>
        <small>{label}</small>
        <b>{value}</b>
      </div>
    </div>
  )
}
