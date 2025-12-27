import { Alert, Snackbar } from '@mui/material'

export type ErrorSnackbarProps = {
  error: string | null
  onClose: () => void
}

export function ErrorSnackbar(props: ErrorSnackbarProps) {
  const { error, onClose } = props

  return (
    <Snackbar open={error !== null} autoHideDuration={6000} onClose={onClose}>
      <Alert severity="error" onClose={onClose}>
        {error}
      </Alert>
    </Snackbar>
  )
}


