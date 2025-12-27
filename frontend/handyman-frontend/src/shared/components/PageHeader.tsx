import { Box, Typography } from '@mui/material'

export type PageHeaderProps = {
  title: string
}

export function PageHeader(props: PageHeaderProps) {
  return (
    <Box>
      <Typography variant="h4" fontWeight={700} textAlign="center">
        {props.title}
      </Typography>
    </Box>
  )
}


