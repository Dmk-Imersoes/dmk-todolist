import { useCallback, useEffect, useRef, useState } from 'react'
import { flushSync } from 'react-dom'
import { Aviso } from '../components/Aviso'
import { Cabecalho } from '../components/Cabecalho'
import { DialogoExclusao } from '../components/DialogoExclusao'
import { FormularioTarefa } from '../components/FormularioTarefa'
import { ItemTarefa } from '../components/ItemTarefa'
import { ErroApi } from '../services/api'
import {
  alterarSituacao, criarTarefa, editarTarefa, excluirTarefa, listarTarefas, TEXTO_SITUACAO,
  type DadosTarefa, type Situacao, type Tarefa,
} from '../services/tarefas'

type Props = { usuario: string; aoSair: () => void; aoExpirar: () => void }

const idBotaoEditar = (tarefaId: number) => `editar-${tarefaId}`

const FALHA_AO_SALVAR = 'Não foi possível salvar. Tente de novo.'

export function Tarefas({ usuario, aoSair, aoExpirar }: Props) {
  const titulo = useRef<HTMLHeadingElement>(null)
  const [tarefas, setTarefas] = useState<Tarefa[] | null>(null)
  const [falhaAoCarregar, setFalhaAoCarregar] = useState(false)
  const [editandoId, setEditandoId] = useState<number | null>(null)
  const [excluindo, setExcluindo] = useState<Tarefa | null>(null)
  const [erroItem, setErroItem] = useState<{ id: number; texto: string } | null>(null)
  const [anuncio, setAnuncio] = useState('')

  /** Leva ao login se a sessão expirou. Nos demais casos, devolve a mensagem a mostrar. */
  const tratar = useCallback((erro: unknown, padrao: string) => {
    if (erro instanceof ErroApi && erro.status === 401) aoExpirar()
    return erro instanceof ErroApi && erro.status === 404 ? erro.message : padrao
  }, [aoExpirar])

  const carregar = useCallback(
    () =>
      listarTarefas().then(
        (lista) => {
          setTarefas(lista)
          setFalhaAoCarregar(false)
        },
        (erro) => {
          tratar(erro, '')
          setFalhaAoCarregar(true)
        },
      ),
    [tratar],
  )

  useEffect(() => {
    void carregar()
  }, [carregar])

  const substituir = (nova: Tarefa) =>
    setTarefas((atuais) => atuais && atuais.map((t) => (t.id === nova.id ? nova : t)))

  async function adicionar(dados: DadosTarefa) {
    try {
      const nova = await criarTarefa(dados)
      // Sem a lista carregada, busca tudo de novo em vez de mostrar só a nova tarefa.
      if (tarefas) setTarefas((atuais) => [nova, ...(atuais ?? [])])
      else void carregar()
      setAnuncio(`“${nova.titulo}” adicionada.`)
    } catch (erro) {
      return tratar(erro, FALHA_AO_SALVAR)
    }
  }

  function encerrarEdicao(id: number) {
    flushSync(() => setEditandoId(null))
    document.getElementById(idBotaoEditar(id))?.focus()
  }

  async function salvar(id: number, dados: DadosTarefa) {
    try {
      const nova = await editarTarefa(id, dados)
      substituir(nova)
      setAnuncio(`“${nova.titulo}” salva.`)
      encerrarEdicao(id)
    } catch (erro) {
      return tratar(erro, FALHA_AO_SALVAR)
    }
  }

  async function mudarSituacao(id: number, situacao: Situacao) {
    setErroItem(null)
    try {
      const nova = await alterarSituacao(id, situacao)
      substituir(nova)
      setAnuncio(`“${nova.titulo}”: ${TEXTO_SITUACAO[nova.situacao]}.`)
    } catch (erro) {
      setErroItem({ id, texto: tratar(erro, FALHA_AO_SALVAR) })
    }
  }

  async function excluir(tarefa: Tarefa) {
    setErroItem(null)
    try {
      await excluirTarefa(tarefa.id)
      flushSync(() => {
        setExcluindo(null)
        setTarefas((atuais) => atuais && atuais.filter((t) => t.id !== tarefa.id))
        setAnuncio(`“${tarefa.titulo}” excluída.`)
      })
      titulo.current?.focus()
    } catch (erro) {
      setErroItem({ id: tarefa.id, texto: tratar(erro, 'Não foi possível excluir. Tente de novo.') })
    }
  }

  return (
    <>
      <Cabecalho usuario={usuario} aoSair={aoSair} />
      <main className="conteudo">
        <h1 ref={titulo} tabIndex={-1}>Minhas tarefas</h1>
        <section className="cartao">
          <FormularioTarefa aoEnviar={adicionar} />
        </section>

        {tarefas === null ? (
          falhaAoCarregar ? (
            <div className="estado">
              <Aviso tipo="erro">Não foi possível carregar as tarefas.</Aviso>
              <button type="button" className="botao botao-secundario" onClick={carregar}>Tentar de novo</button>
            </div>
          ) : (
            <p className="estado" role="status">Carregando tarefas…</p>
          )
        ) : tarefas.length === 0 ? (
          <div className="estado">
            <p><strong>Você ainda não tem tarefas</strong></p>
            <p>Adicione a primeira no formulário acima.</p>
          </div>
        ) : (
          <ul className="lista" aria-label="Tarefas">
            {tarefas.map((tarefa) => (
              <ItemTarefa
                key={tarefa.id}
                tarefa={tarefa}
                idBotaoEditar={idBotaoEditar(tarefa.id)}
                erro={erroItem?.id === tarefa.id ? erroItem.texto : undefined}
                editando={editandoId === tarefa.id}
                edicaoBloqueada={editandoId !== null}
                aoEditar={() => {
                  setErroItem(null)
                  setEditandoId(tarefa.id)
                }}
                aoCancelar={() => encerrarEdicao(tarefa.id)}
                aoSalvar={(dados) => salvar(tarefa.id, dados)}
                aoMudarSituacao={(situacao) => mudarSituacao(tarefa.id, situacao)}
                aoExcluir={() => setExcluindo(tarefa)}
              />
            ))}
          </ul>
        )}

        <p className="so-leitor" aria-live="polite">{anuncio}</p>
      </main>
      {excluindo && (
        <DialogoExclusao
          titulo={excluindo.titulo}
          aoConfirmar={() => excluir(excluindo)}
          aoFechar={() => setExcluindo(null)}
        />
      )}
    </>
  )
}
