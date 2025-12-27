import { useEffect, useState } from 'react'
import type { OrderDto } from '../../../types'
import { listOrders } from '../../../api'
import { createOrdersConnection } from '../../../signalr'

export type UseOrdersFeedParams = {
  onError: (message: string) => void
}

function toErrorMessage(e: unknown, fallback: string) {
  return e instanceof Error ? e.message : fallback
}

export function useOrdersFeed(params: UseOrdersFeedParams) {
  const { onError } = params
  const [orders, setOrders] = useState<OrderDto[]>([])

  useEffect(() => {
    let cancelled = false

    async function load() {
      try {
        const list = await listOrders()
        if (!cancelled) setOrders(list)
      } catch (e) {
        if (!cancelled) onError(toErrorMessage(e, 'Failed to load orders'))
      }
    }

    void load()

    const connection = createOrdersConnection((updated) => {
      setOrders((prev) => {
        const next = [...prev]
        const idx = next.findIndex((x) => x.id === updated.id)
        if (idx >= 0) next[idx] = updated
        else next.unshift(updated)
        return next
      })
    })

    void connection.start().catch((e) => {
      if (!cancelled) onError(toErrorMessage(e, 'SignalR connection failed'))
    })

    return () => {
      cancelled = true
      void connection.stop()
    }
  }, [onError])

  async function refresh() {
    const list = await listOrders()
    setOrders(list)
  }

  return { orders, refresh }
}


