import { Container, Stack } from '@mui/material'
import { useCallback, useState } from 'react'
import { createOrder, moveToInProgress } from './api'
import { CreateOrderCard } from './features/orders/components/CreateOrderCard'
import { OrdersTableCard } from './features/orders/components/OrdersTableCard'
import { useOrdersFeed } from './features/orders/hooks/useOrdersFeed'
import { ErrorSnackbar } from './shared/components/ErrorSnackbar'
import { PageHeader } from './shared/components/PageHeader'

export default function App() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const onError = useCallback((msg: string) => setError(msg), [])
  const { orders, refresh } = useOrdersFeed({ onError })

  async function onCreate(input: { title: string; price: number }) {
    setBusy(true)
    try {
      await createOrder(input)
      // OrderUpdated event will arrive via SignalR, but do a fallback refresh in case.
      await refresh()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Failed to create order')
    } finally {
      setBusy(false)
    }
  }

  async function onMoveToInProgress(orderId: string) {
    setBusy(true)
    try {
      await moveToInProgress(orderId)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Failed to update order')
    } finally {
      setBusy(false)
    }
  }

  return (
    <Container maxWidth="md" sx={{ py: 4 }}>
      <Stack spacing={2}>
        <PageHeader title="Handyman Marketplace" />
        <CreateOrderCard busy={busy} onCreate={onCreate} />
        <OrdersTableCard orders={orders} busy={busy} onMoveToInProgress={onMoveToInProgress} />
      </Stack>

      <ErrorSnackbar error={error} onClose={() => setError(null)} />
    </Container>
  )
}
