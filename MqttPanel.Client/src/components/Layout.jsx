import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { Bell, LayoutGrid, LogOut, Network, Radio } from 'lucide-react'
import { api, auth } from '../api'
import { usePolling } from '../usePolling'

export default function Layout() {
  const navigate = useNavigate()
  const user = auth.get()
  const { data: rules } = usePolling(() => api('/api/rules'), [], 5000)
  const activeAlarms = rules?.filter((r) => r.isActive).length ?? 0

  const logout = () => {
    auth.clear()
    navigate('/login')
  }

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark"><Radio size={18} /></span>
          <div>
            <b>MQTT Panel</b>
            <small>IoT izleme ve yönetim</small>
          </div>
        </div>

        <nav>
          <NavLink to="/" end><LayoutGrid size={18} /> Cihazlar</NavLink>
          <NavLink to="/network"><Network size={18} /> Ağ haritası</NavLink>
          <NavLink to="/alarms">
            <Bell size={18} /> Alarmlar
            {activeAlarms > 0 && <span className="nav-count">{activeAlarms}</span>}
          </NavLink>
        </nav>

        <div className="user">
          <span className="avatar">{user.username[0].toUpperCase()}</span>
          <div>
            <b>{user.username}</b>
            <small>{user.role === 'Admin' ? 'Yönetici' : 'Operatör'}</small>
          </div>
          <button className="icon-btn" title="Çıkış" onClick={logout}><LogOut size={18} /></button>
        </div>
      </aside>

      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}
