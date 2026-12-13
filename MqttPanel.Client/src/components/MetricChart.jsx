import { Area, AreaChart, CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { fmt, metricInfo, time } from '../format'

function ChartTooltip({ active, payload, unit }) {
  if (!active || !payload?.length) return null
  const point = payload[0].payload
  return (
    <div className="chart-tooltip">
      <span>{time(point.createdAt)}</span>
      <b>{fmt(point.value)} {unit}</b>
    </div>
  )
}

// Bir metriğin son ölçümleri: büyük değer + alan grafiği
export function MetricCard({ metric, points }) {
  const info = metricInfo(metric)
  const Icon = info.icon
  const values = points.map((p) => p.value)
  const last = values.at(-1)
  const avg = values.reduce((a, b) => a + b, 0) / values.length
  const gradientId = `grad-${metric}`

  return (
    <div className="card metric">
      <div className="metric-head">
        <span className="metric-icon" style={{ color: info.color, background: info.color + '1f' }}><Icon size={18} /></span>
        <span className="metric-label">{info.label}</span>
      </div>
      <div className="metric-value">
        {fmt(last)}<small>{info.unit}</small>
      </div>
      <div className="metric-stats">
        <span>Min <b>{fmt(Math.min(...values))}</b></span>
        <span>Ort <b>{fmt(avg)}</b></span>
        <span>Maks <b>{fmt(Math.max(...values))}</b></span>
      </div>
      <div className="metric-chart">
        <ResponsiveContainer width="100%" height={170}>
          <AreaChart data={points} margin={{ top: 8, right: 4, left: -16, bottom: 0 }}>
            <defs>
              <linearGradient id={gradientId} x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor={info.color} stopOpacity={0.35} />
                <stop offset="100%" stopColor={info.color} stopOpacity={0} />
              </linearGradient>
            </defs>
            <CartesianGrid vertical={false} stroke="#2a2f37" />
            <XAxis dataKey="createdAt" tickFormatter={time} tick={{ fill: '#8b93a1', fontSize: 11 }}
                   axisLine={false} tickLine={false} minTickGap={40} />
            <YAxis domain={['auto', 'auto']} tick={{ fill: '#8b93a1', fontSize: 11 }}
                   axisLine={false} tickLine={false} width={44} />
            <Tooltip content={<ChartTooltip unit={info.unit} />} cursor={{ stroke: '#8b93a1', strokeDasharray: '3 3' }} />
            <Area type="monotone" dataKey="value" stroke={info.color} strokeWidth={2} fill={`url(#${gradientId})`}
                  dot={false} activeDot={{ r: 4, stroke: '#151a21', strokeWidth: 2 }} isAnimationActive={false} />
          </AreaChart>
        </ResponsiveContainer>
      </div>
    </div>
  )
}

// Cihaz kartındaki küçük çizgi grafik
export function Sparkline({ points, color }) {
  if (points.length < 2) return <div className="sparkline empty-spark" />
  return (
    <div className="sparkline">
      <ResponsiveContainer width="100%" height={36}>
        <LineChart data={points}>
          <YAxis hide domain={['auto', 'auto']} />
          <Line type="monotone" dataKey="value" stroke={color} strokeWidth={2} dot={false} isAnimationActive={false} />
        </LineChart>
      </ResponsiveContainer>
    </div>
  )
}
