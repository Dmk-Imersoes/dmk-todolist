import { ChevronDown, Circle, CircleCheck, CircleDashed } from 'lucide-react'
import type { ComponentProps } from 'react'
import { TEXTO_SITUACAO, type Situacao } from '../services/tarefas'

const APARENCIA = {
  PENDENTE: { classe: 'pendente', Icone: Circle },
  EM_ANDAMENTO: { classe: 'andamento', Icone: CircleDashed },
  CONCLUIDA: { classe: 'concluida', Icone: CircleCheck },
} as const

type Props = Omit<ComponentProps<'select'>, 'onChange' | 'value'> & {
  value: Situacao
  aoMudar: (situacao: Situacao) => void
}

export function SeletorSituacao({ value, aoMudar, ...select }: Props) {
  const { classe, Icone } = APARENCIA[value]

  return (
    <div className={`situacao situacao-${classe}`}>
      <Icone size={20} aria-hidden />
      <select {...select} value={value} onChange={(e) => aoMudar(e.target.value as Situacao)}>
        {Object.entries(TEXTO_SITUACAO).map(([valor, texto]) => (
          <option key={valor} value={valor}>{texto}</option>
        ))}
      </select>
      <ChevronDown size={20} aria-hidden />
    </div>
  )
}
