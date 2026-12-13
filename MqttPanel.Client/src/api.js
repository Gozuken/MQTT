const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5100'

// Girişten sonra API'nin verdiği JWT ve kullanıcı bilgisi tarayıcıda saklanır
export const auth = {
  get: () => JSON.parse(localStorage.getItem('auth') ?? 'null'),
  set: (value) => localStorage.setItem('auth', JSON.stringify(value)),
  clear: () => localStorage.removeItem('auth'),
  isAdmin: () => auth.get()?.role === 'Admin',
}

// Her istekte "Authorization: Bearer <token>" başlığı gönderilir
export async function api(path, { method = 'GET', body } = {}) {
  const token = auth.get()?.token
  const res = await fetch(API_URL + path, {
    method,
    headers: {
      'Content-Type': 'application/json',
      ...(token && { Authorization: `Bearer ${token}` }),
    },
    body: body && JSON.stringify(body),
  })

  if (res.status === 401 && !path.startsWith('/api/auth')) {
    auth.clear()
    window.location.href = '/login'
    return null
  }
  if (!res.ok) throw new Error((await res.text()) || `Hata ${res.status}`)

  const text = await res.text()
  return text ? JSON.parse(text) : null
}
