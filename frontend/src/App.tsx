import { useCallback, useEffect, useState } from 'react'
import { Navigate, Route, Routes } from 'react-router'
import { Aviso } from './components/Aviso'
import { Cadastro } from './pages/Cadastro'
import { Login } from './pages/Login'
import { Tarefas } from './pages/Tarefas'
import { obterUsuarioLogado } from './services/conta'

type Sessao =
  | { estado: 'carregando' }
  | { estado: 'falha' }
  | { estado: 'pronta'; usuario: string | null; aviso?: string }

export function App() {
  const [sessao, setSessao] = useState<Sessao>({ estado: 'carregando' })

  const atualizarSessao = useCallback(
    () => obterUsuarioLogado().then((usuario) => setSessao({ estado: 'pronta', usuario })),
    [],
  )

  const iniciar = useCallback(
    () => atualizarSessao().catch(() => setSessao({ estado: 'falha' })),
    [atualizarSessao],
  )

  useEffect(() => {
    void iniciar()
  }, [iniciar])

  const encerrar = useCallback(
    (aviso?: string) => setSessao({ estado: 'pronta', usuario: null, aviso }),
    [],
  )
  const aoSair = useCallback(() => encerrar(), [encerrar])
  const aoExpirar = useCallback(() => encerrar('Sua sessão expirou. Entre novamente.'), [encerrar])

  if (sessao.estado === 'carregando') return <p className="conteudo" role="status">Carregando…</p>

  if (sessao.estado === 'falha')
    return (
      <main className="conteudo">
        <Aviso tipo="erro">Não foi possível conectar ao servidor.</Aviso>
        <button type="button" className="botao botao-secundario" onClick={iniciar}>Tentar de novo</button>
      </main>
    )

  const { usuario, aviso } = sessao
  if (usuario === null)
    return (
      <Routes>
        <Route path="/login" element={<Login aoEntrar={atualizarSessao} aviso={aviso} />} />
        <Route path="/cadastro" element={<Cadastro />} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    )

  return (
    <Routes>
      <Route
        path="/tarefas"
        element={<Tarefas usuario={usuario} aoSair={aoSair} aoExpirar={aoExpirar} />}
      />
      <Route path="*" element={<Navigate to="/tarefas" replace />} />
    </Routes>
  )
}
