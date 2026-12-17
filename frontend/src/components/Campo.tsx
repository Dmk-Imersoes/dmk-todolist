import { CircleAlert, Eye, EyeOff } from 'lucide-react'
import { useState, type ComponentProps } from 'react'

type Props = Omit<ComponentProps<'input'>, 'onChange' | 'value'> & {
  name: string
  rotulo: string
  value: string
  aoMudar: (valor: string) => void
  ajuda?: string
  erro?: string
  /** Usa uma área de texto em vez de uma linha só. */
  multilinha?: boolean
}

export function Campo({
  name, id = name, rotulo, aoMudar, ajuda, erro, multilinha, type = 'text', ...resto
}: Props) {
  const [senhaVisivel, setSenhaVisivel] = useState(false)
  const ehSenha = type === 'password'
  const idApoio = `${id}-apoio`
  const comuns = {
    id,
    name,
    'aria-invalid': erro ? true : undefined,
    'aria-describedby': erro || ajuda ? idApoio : undefined,
  }

  return (
    <div className="campo">
      <label htmlFor={id}>{rotulo}</label>
      <div className="campo-controle">
        {multilinha ? (
          <textarea {...comuns} rows={2} value={resto.value} onChange={(e) => aoMudar(e.target.value)} />
        ) : (
          <input
            {...resto}
            {...comuns}
            type={ehSenha && senhaVisivel ? 'text' : type}
            onChange={(e) => aoMudar(e.target.value)}
          />
        )}
        {ehSenha && (
          <button
            type="button"
            className="botao-icone"
            aria-label={`${senhaVisivel ? 'Ocultar' : 'Mostrar'} ${rotulo.toLowerCase()}`}
            onClick={() => setSenhaVisivel(!senhaVisivel)}
          >
            {senhaVisivel ? <EyeOff size={20} aria-hidden /> : <Eye size={20} aria-hidden />}
          </button>
        )}
      </div>
      {erro ? (
        <p id={idApoio} className="campo-erro">
          <CircleAlert size={16} aria-hidden /> {erro}
        </p>
      ) : (
        ajuda && <p id={idApoio} className="campo-ajuda">{ajuda}</p>
      )}
    </div>
  )
}
