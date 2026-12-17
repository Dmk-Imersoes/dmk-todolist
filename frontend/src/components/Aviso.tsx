import { CircleAlert } from 'lucide-react'

type Props = { tipo: 'erro' | 'info'; children: string }

export function Aviso({ tipo, children }: Props) {
  return (
    <p className={`aviso aviso-${tipo}`} role={tipo === 'erro' ? 'alert' : 'status'}>
      {tipo === 'erro' && <CircleAlert size={20} aria-hidden />}
      {children}
    </p>
  )
}
