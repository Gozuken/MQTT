import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { auth } from './api'
import Layout from './components/Layout'
import Login from './pages/Login'
import Devices from './pages/Devices'
import DeviceDetail from './pages/DeviceDetail'
import Alarms from './pages/Alarms'

function RequireAuth({ children }) {
  return auth.get() ? children : <Navigate to="/login" replace />
}

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route element={<RequireAuth><Layout /></RequireAuth>}>
          <Route path="/" element={<Devices />} />
          <Route path="/devices/:id" element={<DeviceDetail />} />
          <Route path="/alarms" element={<Alarms />} />
        </Route>
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  )
}
