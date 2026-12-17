import { LogOut } from 'lucide-react'
import { useState } from 'react'
import { sair } from '../services/conta'
import { Aviso } from './Aviso'

type Props = { usuario: string; aoSair: () => void }

export function Cabecalho({ usuario, aoSair }: Props) {
  const [erro, setErro] = useState(false)
  const [saindo, setSaindo] = useState(false)

  async function encerrar() {
    setErro(false)
    setSaindo(true)
    try {
      await sair()
      aoSair()
    } catch {
      setErro(true)
      setSaindo(false)
    }
  }

  return (
    <header className="cabecalho">
      <div className="cabecalho-conteudo">
        <img src="/logo.svg" alt="" width={32} height={32} />
        <span className="cabecalho-nome">Lista de Tarefas</span>
        <span className="cabecalho-usuario">{usuario}</span>
        <button type="button" className="botao botao-secundario" onClick={encerrar} disabled={saindo}>
          <LogOut size={20} aria-hidden /> {saindo ? 'Saindo…' : 'Sair'}
        </button>
      </div>
      {erro && <Aviso tipo="erro">Não foi possível sair. Tente de novo.</Aviso>}
    </header>
  )
}
