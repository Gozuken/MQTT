import { useCallback, useEffect, useState } from 'react'

// Veriyi yükler ve belirli aralıklarla tekrar yükler (canlı panel)
export function usePolling(load, deps, intervalMs = 3000) {
  const [data, setData] = useState(null)
  const [error, setError] = useState(null)

  // eslint-disable-next-line react-hooks/exhaustive-deps
  const reload = useCallback(async () => {
    try {
      setData(await load())
      setError(null)
    } catch (e) {
      setError(e.message)
    }
  }, deps)

  useEffect(() => {
    reload()
    const timer = setInterval(reload, intervalMs)
    return () => clearInterval(timer)
  }, [reload, intervalMs])

  return { data, error, reload }
}
