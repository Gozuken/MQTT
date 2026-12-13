import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Lock, Radio, User } from 'lucide-react'
import { api, auth } from '../api'

export default function Login() {
  const navigate = useNavigate()
  const [form, setForm] = useState({ username: '', password: '' })
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault()
    setBusy(true)
    setError('')
    try {
      const res = await api('/api/auth/login', { method: 'POST', body: form })
      auth.set({ token: res.token, role: res.role, username: form.username })
      navigate('/')
    } catch {
      setError('Kullanıcı adı veya şifre hatalı.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="login-page">
      <form className="login-card" onSubmit={submit}>
        <span className="brand-mark big"><Radio size={26} /></span>
        <h1>MQTT Panel</h1>
        <p className="muted">IoT cihaz izleme ve yönetim paneli</p>

        <label className="field with-icon">
          <User size={16} />
          <input placeholder="Kullanıcı adı" autoFocus required value={form.username}
                 onChange={(e) => setForm({ ...form, username: e.target.value })} />
        </label>
        <label className="field with-icon">
          <Lock size={16} />
          <input type="password" placeholder="Şifre" required value={form.password}
                 onChange={(e) => setForm({ ...form, password: e.target.value })} />
        </label>

        {error && <div className="form-error">{error}</div>}
        <button className="btn primary wide" disabled={busy}>{busy ? 'Giriş yapılıyor…' : 'Giriş yap'}</button>
      </form>
    </div>
  )
}
