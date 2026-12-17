import { useEffect, useId, useRef, useState } from 'react'

type Props = {
  titulo: string
  /** Exclui a tarefa. O diálogo fecha ao terminar, com ou sem erro. */
  aoConfirmar: () => Promise<void>
  aoFechar: () => void
}

export function DialogoExclusao({ titulo, aoConfirmar, aoFechar }: Props) {
  const id = useId()
  const dialogo = useRef<HTMLDialogElement>(null)
  const [excluindo, setExcluindo] = useState(false)

  useEffect(() => {
    const elemento = dialogo.current
    // Abre com o foco em "Cancelar", o primeiro botão.
    if (elemento && !elemento.open) elemento.showModal()
  }, [])

  // close() devolve o foco ao botão que abriu o diálogo.
  const fechar = () => dialogo.current?.close()

  async function confirmar() {
    setExcluindo(true)
    await aoConfirmar()
    fechar()
  }

  return (
    <dialog
      ref={dialogo}
      className="dialogo"
      aria-labelledby={`${id}-titulo`}
      aria-describedby={`${id}-texto`}
      onCancel={(e) => excluindo && e.preventDefault()}
      onClose={aoFechar}
    >
      <h2 id={`${id}-titulo`}>Excluir tarefa?</h2>
      <p id={`${id}-texto`}>“{titulo}” será excluída definitivamente.</p>
      <div className="acoes">
        <button type="button" className="botao botao-secundario" onClick={fechar} disabled={excluindo}>
          Cancelar
        </button>
        <button type="button" className="botao botao-perigo" onClick={confirmar} disabled={excluindo}>
          {excluindo ? 'Excluindo…' : 'Excluir'}
        </button>
      </div>
    </dialog>
  )
}
