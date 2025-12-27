import {
  Button,
  Chip,
  Paper,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material'
import type { OrderDto } from '../../../types'
import { statusColor } from '../utils/statusColor'

export type OrdersTableCardProps = {
  orders: OrderDto[]
  busy: boolean
  onMoveToInProgress: (orderId: string) => void | Promise<void>
}

export function OrdersTableCard(props: OrdersTableCardProps) {
  const { orders, busy, onMoveToInProgress } = props

  return (
    <Paper variant="outlined" sx={{ p: 2 }}>
      <Stack spacing={2}>
        <Stack direction="row" alignItems="center" justifyContent="space-between">
          <Typography variant="h6">Orders</Typography>
          <Typography variant="body2" color="text.secondary">
            Total: {orders.length}
          </Typography>
        </Stack>

        <TableContainer>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Title</TableCell>
                <TableCell align="right">Price</TableCell>
                <TableCell>Status</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {orders.map((o) => (
                <TableRow key={o.id}>
                  <TableCell>{o.title}</TableCell>
                  <TableCell align="right">{o.price.toFixed(2)}</TableCell>
                  <TableCell>
                    <Chip size="small" label={o.status} color={statusColor(o.status)} />
                  </TableCell>
                  <TableCell align="right">
                    <Stack direction="row" spacing={1} justifyContent="flex-end">
                      <Button
                        size="small"
                        variant="outlined"
                        disabled={busy || o.status !== 'New'}
                        onClick={() => void onMoveToInProgress(o.id)}
                      >
                        Move to InProgress
                      </Button>
                    </Stack>
                  </TableCell>
                </TableRow>
              ))}

              {orders.length === 0 && (
                <TableRow>
                  <TableCell colSpan={4}>
                    <Typography variant="body2" color="text.secondary">
                      No orders yet. Create one above.
                    </Typography>
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
      </Stack>
    </Paper>
  )
}


