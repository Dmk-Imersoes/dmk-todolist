import { useState, type SubmitEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { Aviso } from '../components/Aviso'
import { Campo } from '../components/Campo'
import { CartaoAcesso } from '../components/CartaoAcesso'
import { ErroApi } from '../services/api'
import { criarConta } from '../services/conta'

const vazio = { usuario: '', senha: '', confirmacao: '' }
type Valores = typeof vazio

const AJUDA_USUARIO = 'De 3 a 30 caracteres: letras sem acento, números, ponto, hífen ou sublinhado'
const AJUDA_SENHA = 'De 8 a 64 caracteres'

/** Repete as regras da API para responder sem esperar o servidor, que valida de novo. */
function validar({ usuario, senha, confirmacao }: Valores): Valores {
  const erros = { ...vazio }
  if (!usuario) erros.usuario = 'Informe o usuário'
  else if (!/^[A-Za-z0-9._-]{3,30}$/.test(usuario)) erros.usuario = `Use ${AJUDA_USUARIO.toLowerCase()}`
  if (!senha) erros.senha = 'Informe a senha'
  else if (senha.length < 8 || senha.length > 64) erros.senha = `Use ${AJUDA_SENHA.toLowerCase()}`
  if (confirmacao !== senha) erros.confirmacao = 'As senhas não conferem'
  return erros
}

export function Cadastro() {
  const navigate = useNavigate()
  const [valores, setValores] = useState(vazio)
  const [tentou, setTentou] = useState(false)
  const [errosApi, setErrosApi] = useState<Partial<Valores>>({})
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  const erros = validar(valores)

  const campo = (name: keyof Valores) => ({
    name,
    value: valores[name],
    erro: tentou ? erros[name] || errosApi[name] : '',
    aoMudar: (valor: string) => {
      setValores({ ...valores, [name]: valor })
      setErrosApi({ ...errosApi, [name]: undefined })
    },
  })

  async function enviar(evento: SubmitEvent<HTMLFormElement>) {
    evento.preventDefault()
    const formulario = evento.currentTarget
    const focarPrimeiro = (comErro: Partial<Valores>) => {
      const nome = (['usuario', 'senha', 'confirmacao'] as const).find((n) => comErro[n])
      if (nome) formulario.querySelector<HTMLInputElement>(`#${nome}`)?.focus()
      return nome !== undefined
    }

    setTentou(true)
    setErro('')
    if (focarPrimeiro(erros)) return

    setEnviando(true)
    try {
      await criarConta(valores.usuario, valores.senha)
      navigate('/login', { state: { mensagem: 'Conta criada. Faça o login.' } })
    } catch (e) {
      setEnviando(false)
      const recusados: Partial<Valores> =
        e instanceof ErroApi ? (e.status === 409 ? { usuario: e.message } : e.campos) : {}
      setErrosApi(recusados)
      if (!focarPrimeiro(recusados)) setErro('Não foi possível criar a conta. Tente de novo.')
    }
  }

  return (
    <CartaoAcesso titulo="Criar conta">
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <form onSubmit={enviar} noValidate>
        <Campo
          {...campo('usuario')}
          rotulo="Usuário"
          ajuda={AJUDA_USUARIO}
          autoComplete="username"
          autoCapitalize="none"
          spellCheck={false}
        />
        <Campo
          {...campo('senha')}
          rotulo="Senha"
          type="password"
          ajuda={AJUDA_SENHA}
          autoComplete="new-password"
        />
        <Campo
          {...campo('confirmacao')}
          rotulo="Confirmação de senha"
          type="password"
          autoComplete="new-password"
        />
        <p className="acesso-lembrete">Guarde sua senha. Não é possível recuperá-la depois.</p>
        <button type="submit" className="botao botao-principal" disabled={enviando}>
          {enviando ? 'Criando conta…' : 'Criar conta'}
        </button>
      </form>
      <p className="acesso-troca">
        Já tem conta? <Link to="/login">Entrar</Link>
      </p>
    </CartaoAcesso>
  )
}
