import { requisitar } from './api'

export type Situacao = 'PENDENTE' | 'EM_ANDAMENTO' | 'CONCLUIDA'

export const TEXTO_SITUACAO: Record<Situacao, string> = {
  PENDENTE: 'Pendente',
  EM_ANDAMENTO: 'Em andamento',
  CONCLUIDA: 'Concluída',
}

export type DadosTarefa = { titulo: string; descricao: string; situacao: Situacao }

export type Tarefa = {
  id: number
  titulo: string
  descricao: string | null
  situacao: Situacao
  criadaEm: string
}

export const listarTarefas = () => requisitar<Tarefa[]>('GET', '/tarefas')

export const criarTarefa = (dados: DadosTarefa) => requisitar<Tarefa>('POST', '/tarefas', dados)

export const editarTarefa = (id: number, { titulo, descricao }: DadosTarefa) =>
  requisitar<Tarefa>('PUT', `/tarefas/${id}`, { titulo, descricao })

export const alterarSituacao = (id: number, situacao: Situacao) =>
  requisitar<Tarefa>('PATCH', `/tarefas/${id}/situacao`, { situacao })

export const excluirTarefa = (id: number) => requisitar('DELETE', `/tarefas/${id}`)
