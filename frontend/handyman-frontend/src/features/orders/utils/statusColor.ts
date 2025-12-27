import type { OrderStatus } from '../../../types'

export function statusColor(status: OrderStatus): 'default' | 'info' | 'success' {
  switch (status) {
    case 'New':
      return 'default'
    case 'InProgress':
      return 'info'
    case 'Paid':
      return 'success'
  }
}


