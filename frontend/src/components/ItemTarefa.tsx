import { Pencil, Trash2 } from 'lucide-react'
import { useRef, useState } from 'react'
import { flushSync } from 'react-dom'
import type { DadosTarefa, Situacao, Tarefa } from '../services/tarefas'
import { Aviso } from './Aviso'
import { FormularioTarefa } from './FormularioTarefa'
import { SeletorSituacao } from './SeletorSituacao'

type Props = {
  tarefa: Tarefa
  idBotaoEditar: string
  erro?: string
  editando: boolean
  /** Outro item está em edição. Só um pode ser editado por vez. */
  edicaoBloqueada: boolean
  aoEditar: () => void
  aoCancelar: () => void
  aoSalvar: (dados: DadosTarefa) => Promise<string | undefined>
  aoMudarSituacao: (situacao: Situacao) => Promise<void>
  aoExcluir: () => void
}

export function ItemTarefa({
  tarefa, idBotaoEditar, erro, editando, edicaoBloqueada,
  aoEditar, aoCancelar, aoSalvar, aoMudarSituacao, aoExcluir,
}: Props) {
  const seletor = useRef<HTMLDivElement>(null)
  const [gravando, setGravando] = useState<Situacao | null>(null)

  async function mudarSituacao(situacao: Situacao) {
    setGravando(situacao)
    await aoMudarSituacao(situacao)
    flushSync(() => setGravando(null))
    // Ao ser desabilitado durante a gravação, o seletor pode ter perdido o foco.
    if (document.activeElement === document.body) seletor.current?.querySelector('select')?.focus()
  }

  if (editando)
    return (
      <li className="item">
        <FormularioTarefa tarefa={tarefa} aoEnviar={aoSalvar} aoCancelar={aoCancelar} />
      </li>
    )

  return (
    <li className="item">
      <div className="item-topo">
        <h2 className={tarefa.situacao === 'CONCLUIDA' ? 'item-concluido' : undefined}>{tarefa.titulo}</h2>
        <button
          type="button"
          id={idBotaoEditar}
          className="botao-icone"
          aria-label={`Editar ${tarefa.titulo}`}
          title="Editar"
          disabled={edicaoBloqueada}
          onClick={aoEditar}
        >
          <Pencil size={20} aria-hidden />
        </button>
        <button
          type="button"
          className="botao-icone"
          aria-label={`Excluir ${tarefa.titulo}`}
          title="Excluir"
          onClick={aoExcluir}
        >
          <Trash2 size={20} aria-hidden />
        </button>
      </div>
      {tarefa.descricao && <p className="item-descricao">{tarefa.descricao}</p>}
      <div ref={seletor} className="item-situacao">
        <SeletorSituacao
          aria-label={`Situação de ${tarefa.titulo}`}
          value={gravando ?? tarefa.situacao}
          disabled={gravando !== null}
          aoMudar={mudarSituacao}
        />
      </div>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
    </li>
  )
}
