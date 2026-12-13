import { Activity, Droplets, Thermometer } from 'lucide-react'

// Renkler: dataviz paletinin koyu tema adımları (her metrik kendi grafiğinde, tek seri)
const METRICS = {
  temperature: { label: 'Sıcaklık', unit: '°C', color: '#e76624', icon: Thermometer },
  humidity: { label: 'Nem', unit: '%', color: '#338ced', icon: Droplets },
}

export const metricInfo = (metric) =>
  METRICS[metric] ?? { label: metric, unit: '', color: '#9887ef', icon: Activity }

export const knownMetrics = Object.keys(METRICS)

// Ölçümlerdeki metrikler, her zaman aynı sırada (önce sıcaklık, sonra nem)
export const metricsOf = (telemetry) => {
  const order = (m) => (knownMetrics.includes(m) ? knownMetrics.indexOf(m) : 99)
  return [...new Set(telemetry.map((t) => t.metric))].sort((a, b) => order(a) - order(b))
}

export const time = (iso) =>
  new Date(iso).toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit', second: '2-digit' })

export const dateTime = (iso) =>
  new Date(iso).toLocaleString('tr-TR', { day: '2-digit', month: 'short', hour: '2-digit', minute: '2-digit', second: '2-digit' })

export const timeAgo = (iso) => {
  const s = Math.round((Date.now() - new Date(iso)) / 1000)
  if (s < 60) return `${s} sn önce`
  if (s < 3600) return `${Math.floor(s / 60)} dk önce`
  if (s < 86400) return `${Math.floor(s / 3600)} sa önce`
  return dateTime(iso)
}

// "temperature = 31.2 (> 30)" → "Sıcaklık = 31.2 (> 30)"
export const prettyMessage = (message) => {
  const [metric, ...rest] = message.split(' ')
  return [metricInfo(metric).label, ...rest].join(' ')
}

export const fmt = (value) => (Math.round(value * 10) / 10).toLocaleString('tr-TR')
