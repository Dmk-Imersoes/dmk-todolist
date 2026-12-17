/** Resposta de erro da API, no formato ProblemDetails. */
export class ErroApi extends Error {
  readonly status: number
  /** Primeira mensagem de cada campo inválido. */
  readonly campos: Record<string, string>

  constructor(status: number, titulo: string, campos: Record<string, string>) {
    super(titulo)
    this.status = status
    this.campos = campos
  }
}

export async function requisitar<T = void>(metodo: string, rota: string, corpo?: unknown): Promise<T> {
  const resposta = await fetch(`/api${rota}`, {
    method: metodo,
    headers: corpo === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: corpo === undefined ? undefined : JSON.stringify(corpo),
  })

  if (!resposta.ok) {
    const problema = await resposta.json().catch(() => ({}))
    const campos = Object.entries((problema.errors ?? {}) as Record<string, string[]>)
    throw new ErroApi(
      resposta.status,
      problema.title ?? '',
      Object.fromEntries(campos.map(([campo, mensagens]) => [campo, mensagens[0]])),
    )
  }

  return (resposta.status === 204 ? undefined : await resposta.json()) as T
}
