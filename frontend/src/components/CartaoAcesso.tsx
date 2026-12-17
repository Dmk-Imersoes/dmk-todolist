import type { ReactNode } from 'react'

/** Moldura comum às telas de login e cadastro. */
export function CartaoAcesso({ titulo, children }: { titulo: string; children: ReactNode }) {
  return (
    <main className="acesso">
      <div className="acesso-marca">
        <img src="/logo.svg" alt="" width={56} height={56} />
        <span>Lista de Tarefas</span>
      </div>
      <section className="cartao">
        <h1>{titulo}</h1>
        {children}
      </section>
    </main>
  )
}
