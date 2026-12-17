import { useState, type SubmitEvent } from 'react'
import { Link, useLocation } from 'react-router'
import { Aviso } from '../components/Aviso'
import { Campo } from '../components/Campo'
import { CartaoAcesso } from '../components/CartaoAcesso'
import { ErroApi } from '../services/api'
import { entrar } from '../services/conta'

type Props = {
  aoEntrar: () => Promise<void>
  /** Motivo de a pessoa ter voltado ao login, como a sessão expirada. */
  aviso?: string
}

export function Login({ aoEntrar, aviso }: Props) {
  const mensagem = (useLocation().state as { mensagem?: string } | null)?.mensagem ?? aviso
  const [usuario, setUsuario] = useState('')
  const [senha, setSenha] = useState('')
  const [tentou, setTentou] = useState(false)
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  const erroUsuario = usuario.trim() ? '' : 'Informe o usuário'
  const erroSenha = senha ? '' : 'Informe a senha'

  async function enviar(evento: SubmitEvent<HTMLFormElement>) {
    evento.preventDefault()
    const formulario = evento.currentTarget
    const focar = (campo: string) => formulario.querySelector<HTMLInputElement>(`#${campo}`)?.focus()

    setTentou(true)
    setErro('')
    if (erroUsuario || erroSenha) return focar(erroUsuario ? 'usuario' : 'senha')

    setEnviando(true)
    try {
      await entrar(usuario.trim(), senha)
      await aoEntrar()
    } catch (e) {
      const recusado = e instanceof ErroApi && e.status === 401
      setErro(recusado ? 'Usuário ou senha inválidos' : 'Não foi possível entrar. Tente de novo.')
      setEnviando(false)
      focar('senha')
    }
  }

  return (
    <CartaoAcesso titulo="Entrar">
      {erro ? <Aviso tipo="erro">{erro}</Aviso> : mensagem && <Aviso tipo="info">{mensagem}</Aviso>}
      <form onSubmit={enviar} noValidate>
        <Campo
          name="usuario"
          rotulo="Usuário"
          autoComplete="username"
          autoCapitalize="none"
          spellCheck={false}
          value={usuario}
          aoMudar={setUsuario}
          erro={tentou ? erroUsuario : ''}
        />
        <Campo
          name="senha"
          rotulo="Senha"
          type="password"
          autoComplete="current-password"
          value={senha}
          aoMudar={setSenha}
          erro={tentou ? erroSenha : ''}
        />
        <button type="submit" className="botao botao-principal" disabled={enviando}>
          {enviando ? 'Entrando…' : 'Entrar'}
        </button>
      </form>
      <p className="acesso-troca">
        Não tem conta? <Link to="/cadastro">Criar conta</Link>
      </p>
    </CartaoAcesso>
  )
}
