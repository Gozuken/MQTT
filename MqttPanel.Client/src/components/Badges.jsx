import { AlertTriangle, CheckCircle2, CirclePause, CirclePlay } from 'lucide-react'

// Durum her zaman ikon + yazı ile gösterilir, sadece renkle değil
export function StatusBadge({ isOn }) {
  return isOn
    ? <span className="badge good"><CirclePlay size={14} /> Çalışıyor</span>
    : <span className="badge muted"><CirclePause size={14} /> Durdu</span>
}

export function AlarmBadge({ active }) {
  return active
    ? <span className="badge critical"><AlertTriangle size={14} /> Alarmda</span>
    : <span className="badge good-soft"><CheckCircle2 size={14} /> Normal</span>
}

export function LiveDot() {
  return <span className="live"><span className="live-dot" /> Canlı</span>
}
