import { Button, Paper, Stack, TextField, Typography } from '@mui/material'
import { useState } from 'react'

export type CreateOrderCardProps = {
  busy: boolean
  onCreate: (input: { title: string; price: number }) => Promise<void> | void
}

export function CreateOrderCard(props: CreateOrderCardProps) {
  const { busy, onCreate } = props

  const [title, setTitle] = useState('')
  const [price, setPrice] = useState('100')

  const parsedPrice = Number(price)
  const canSubmit = title.trim().length > 0 && parsedPrice > 0 && !Number.isNaN(parsedPrice)

  async function handleCreate() {
    await onCreate({ title, price: parsedPrice })
    setTitle('')
    setPrice('100')
  }

  return (
    <Paper variant="outlined" sx={{ p: 2 }}>
      <Stack spacing={2}>
        <Typography variant="h6">Create Order</Typography>

        <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
          <TextField
            label="Title"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            fullWidth
            disabled={busy}
          />
          <TextField
            label="Price"
            value={price}
            onChange={(e) => setPrice(e.target.value)}
            type="number"
            inputProps={{ min: 0, step: 0.01 }}
            disabled={busy}
            sx={{ width: { xs: '100%', sm: 200 } }}
          />
          <Button
            variant="contained"
            onClick={() => void handleCreate()}
            disabled={busy || !canSubmit}
            sx={{ minWidth: 160 }}
          >
            Create Order
          </Button>
        </Stack>
      </Stack>
    </Paper>
  )
}


