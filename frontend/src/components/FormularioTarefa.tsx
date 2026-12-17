import { Plus } from 'lucide-react'
import { useId, useRef, useState, type SubmitEvent } from 'react'
import type { DadosTarefa, Tarefa } from '../services/tarefas'
import { Aviso } from './Aviso'
import { Campo } from './Campo'
import { SeletorSituacao } from './SeletorSituacao'

const LIMITE_TITULO = 100
const LIMITE_DESCRICAO = 1000

type Props = {
  /** Tarefa em edição. Sem ela, o formulário cadastra uma nova. */
  tarefa?: Tarefa
  /** Grava os dados e devolve a mensagem de erro, se houver. */
  aoEnviar: (dados: DadosTarefa) => Promise<string | undefined>
  aoCancelar?: () => void
}

function contador(texto: string, limite: number) {
  const restantes = limite - texto.trim().length
  if (restantes > 20) return undefined
  const n = Math.abs(restantes)
  const caracteres = n === 1 ? 'caractere' : 'caracteres'
  if (restantes < 0) return `${n} ${caracteres} a mais`
  return `${n} ${caracteres} ${n === 1 ? 'restante' : 'restantes'}`
}

export function FormularioTarefa({ tarefa, aoEnviar, aoCancelar }: Props) {
  const id = useId()
  const formulario = useRef<HTMLFormElement>(null)
  const [titulo, setTitulo] = useState(tarefa?.titulo ?? '')
  const [descricao, setDescricao] = useState(tarefa?.descricao ?? '')
  const [situacao, setSituacao] = useState(tarefa?.situacao ?? 'PENDENTE')
  const [tentou, setTentou] = useState(false)
  const [erro, setErro] = useState<string>()
  const [enviando, setEnviando] = useState(false)

  const erroTitulo = !titulo.trim()
    ? 'Informe o título'
    : titulo.trim().length > LIMITE_TITULO ? `Use até ${LIMITE_TITULO} caracteres` : ''
  const erroDescricao =
    descricao.trim().length > LIMITE_DESCRICAO ? `Use até ${LIMITE_DESCRICAO} caracteres` : ''

  const focar = (nome: string) =>
    formulario.current?.querySelector<HTMLElement>(`[name="${nome}"]`)?.focus()

  async function enviar(evento: SubmitEvent<HTMLFormElement>) {
    evento.preventDefault()
    setTentou(true)
    setErro(undefined)
    if (erroTitulo || erroDescricao) return focar(erroTitulo ? 'titulo' : 'descricao')

    setEnviando(true)
    const falha = await aoEnviar({ titulo: titulo.trim(), descricao: descricao.trim(), situacao })
    setEnviando(false)
    setErro(falha)
    if (falha || tarefa) return

    setTitulo('')
    setDescricao('')
    setSituacao('PENDENTE')
    setTentou(false)
    focar('titulo')
  }

  return (
    <form
      ref={formulario}
      className="formulario-tarefa"
      aria-label={tarefa ? `Editar ${tarefa.titulo}` : 'Nova tarefa'}
      onSubmit={enviar}
      noValidate
    >
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <Campo
        id={`${id}-titulo`}
        name="titulo"
        rotulo="Título"
        autoComplete="off"
        autoFocus={tarefa !== undefined}
        value={titulo}
        aoMudar={setTitulo}
        ajuda={contador(titulo, LIMITE_TITULO)}
        erro={tentou ? erroTitulo : ''}
      />
      <Campo
        id={`${id}-descricao`}
        name="descricao"
        rotulo="Descrição (opcional)"
        multilinha
        value={descricao}
        aoMudar={setDescricao}
        ajuda={contador(descricao, LIMITE_DESCRICAO)}
        erro={tentou ? erroDescricao : ''}
      />
      <div className="formulario-tarefa-rodape">
        {!tarefa && (
          <div className="campo">
            <label htmlFor={`${id}-situacao`}>Situação</label>
            <SeletorSituacao id={`${id}-situacao`} value={situacao} aoMudar={setSituacao} />
          </div>
        )}
        <div className="acoes">
          {aoCancelar && (
            <button type="button" className="botao botao-secundario" onClick={aoCancelar} disabled={enviando}>
              Cancelar
            </button>
          )}
          <button type="submit" className="botao botao-principal" disabled={enviando}>
            {tarefa ? (enviando ? 'Salvando…' : 'Salvar') : (
              <>
                <Plus size={20} aria-hidden /> {enviando ? 'Adicionando…' : 'Adicionar'}
              </>
            )}
          </button>
        </div>
      </div>
    </form>
  )
}
