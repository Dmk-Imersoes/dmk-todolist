import { ErroApi, requisitar } from './api'

export const criarConta = (usuario: string, senha: string) =>
  requisitar('POST', '/usuarios', { usuario, senha })

export const entrar = (usuario: string, senha: string) =>
  requisitar('POST', '/auth/login', { usuario, senha })

export const sair = () => requisitar('POST', '/auth/logout')

/** Nome do usuário logado, ou null se não houver sessão ativa. */
export async function obterUsuarioLogado(): Promise<string | null> {
  try {
    return (await requisitar<{ usuario: string }>('GET', '/auth/me')).usuario
  } catch (erro) {
    if (erro instanceof ErroApi && erro.status === 401) return null
    throw erro
  }
}
