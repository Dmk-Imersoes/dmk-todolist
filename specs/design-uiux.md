# Design e UI/UX: Lista de Tarefas

Define a aparência e o comportamento das telas do front-end. Os fluxos estão em [caso-usos.md](caso-usos.md), e as tecnologias, em [architecture.md](architecture.md).

## 1. Princípios

1. **Tudo em uma tela.** Depois do login, nenhuma ação leva o usuário para outra página.
2. **A tarefa vem primeiro.** O título é o elemento mais forte da lista. Botões e ícones ficam em segundo plano.
3. **Situação legível sem depender da cor.** Toda situação tem cor, ícone e texto.
4. **Resposta no lugar da ação.** Erros e confirmações aparecem junto ao que o usuário acabou de fazer.

## 2. Logo

<img src="assets/logo.svg" alt="Logo: marca de conferido e linhas de uma lista" width="96" height="96">

O ícone mostra um item conferido e outro por fazer. O arquivo é [assets/logo.svg](assets/logo.svg).

| Uso | Tamanho |
|---|---|
| Favicon | 16 e 32 px |
| Cabeçalho da tela de tarefas | 32 px, com o nome "Lista de Tarefas" ao lado |
| Login e cadastro | 56 px, com o nome abaixo |

- O espaço livre ao redor é de, no mínimo, 1/4 da largura do ícone.
- As cores e as proporções não mudam, e o ícone não recebe sombra nem contorno.
- Ao lado do nome escrito, o ícone é decorativo: use `alt=""`.

## 3. Cores

### Base

| Token | Cor | Uso |
|---|---|---|
| `--cor-fundo` | `#F7F5F7` | Fundo da página |
| `--cor-superficie` | `#FFFFFF` | Formulários, itens da lista e diálogos |
| `--cor-texto` | `#221C21` | Títulos e texto principal |
| `--cor-texto-secundario` | `#645B62` | Descrição, textos de ajuda e ícones |
| `--cor-divisoria` | `#E3DDE2` | Contorno de cartões e linhas divisórias |
| `--cor-borda-campo` | `#8C828A` | Contorno de campos e botões secundários |
| `--cor-primaria` | `#6B2A58` | Botão principal, links e foco |
| `--cor-primaria-hover` | `#541F45` | Botão principal sob o cursor |
| `--cor-perigo` | `#B3261E` | Mensagens de erro e botão de exclusão |
| `--cor-perigo-hover` | `#8F1D17` | Botão de exclusão sob o cursor |
| `--cor-perigo-fundo` | `#FCEBEA` | Fundo do aviso de erro |

### Situações

| Situação | Texto e ícone | Fundo | Ícone (Lucide) |
|---|---|---|---|
| Pendente | `#7A4B00` | `#FDF0D5` | `Circle` |
| Em andamento | `#1F4E99` | `#E4EDFB` | `CircleDashed` |
| Concluída | `#23643A` | `#E2F3E7` | `CircleCheck` |

Todos os pares de texto e fundo definidos aqui têm contraste de pelo menos 5,6:1, acima dos 4,5:1 exigidos pelo nível AA das WCAG. O contorno dos campos tem pelo menos 3,4:1, acima do mínimo de 3:1.

As cores de situação não são usadas para outros fins. Esta versão tem somente tema claro.

## 4. Tipografia

A fonte é a **Figtree**, gratuita e de código aberto. Ela é instalada pelo pacote `@fontsource-variable/figtree` e servida pela própria aplicação, sem requisições a terceiros.

| Estilo | Tamanho / altura da linha | Peso | Uso |
|---|---|---|---|
| Título da página | 24 / 32 px | 700 | "Entrar", "Criar conta", "Minhas tarefas" |
| Título da tarefa | 17 / 24 px | 600 | Itens da lista e título de diálogos |
| Corpo | 16 / 24 px | 400 | Descrição, campos e mensagens |
| Rótulo | 14 / 20 px | 600 | Rótulos de campos, botões e situação |
| Apoio | 14 / 20 px | 400 | Ajuda e erros de campo |

- No código, os tamanhos usam `rem`, para respeitar a preferência de fonte do navegador.
- Os campos usam no mínimo 16 px, o que evita o zoom automático do Safari no iPhone.
- Textos da interface usam maiúscula só na primeira palavra: "Criar conta", não "CRIAR CONTA" nem "Criar Conta".

## 5. Ícones

Os ícones são da biblioteca **Lucide** (`lucide-react`), com 20 px e traço de 2 px.

| Ação | Ícone |
|---|---|
| Adicionar | `Plus` |
| Editar | `Pencil` |
| Excluir | `Trash2` |
| Sair | `LogOut` |
| Mostrar / ocultar senha | `Eye` / `EyeOff` |
| Erro | `CircleAlert` |

Botões só com ícone são permitidos apenas em Editar, Excluir e Mostrar senha. Eles precisam de um nome acessível que identifique o alvo, como `aria-label="Editar Comprar café"`.

## 6. Espaçamento e forma

- **Espaçamento:** múltiplos de 4 px, na escala 4, 8, 12, 16, 24, 32 e 48.
- **Cantos:** 8 px em campos e botões; 12 px em cartões e diálogos; totalmente arredondados só na situação.
- **Sombra:** somente em diálogos e avisos flutuantes. Os cartões usam contorno.
- **Área de toque:** no mínimo 44 × 44 px em botões, campos e seletores.

### Tokens em CSS

```css
:root {
  --cor-fundo: #F7F5F7;
  --cor-superficie: #FFFFFF;
  --cor-texto: #221C21;
  --cor-texto-secundario: #645B62;
  --cor-divisoria: #E3DDE2;
  --cor-borda-campo: #8C828A;
  --cor-primaria: #6B2A58;
  --cor-primaria-hover: #541F45;
  --cor-perigo: #B3261E;
  --cor-perigo-hover: #8F1D17;
  --cor-perigo-fundo: #FCEBEA;

  --cor-pendente: #7A4B00;
  --cor-pendente-fundo: #FDF0D5;
  --cor-andamento: #1F4E99;
  --cor-andamento-fundo: #E4EDFB;
  --cor-concluida: #23643A;
  --cor-concluida-fundo: #E2F3E7;

  --fonte: "Figtree Variable", system-ui, sans-serif;

  --raio-controle: 8px;
  --raio-cartao: 12px;
  --sombra-flutuante: 0 8px 24px rgb(34 28 33 / 0.18);
}
```

## 7. Telas

### Login e cadastro

As duas telas usam o mesmo cartão centralizado, com largura máxima de 400 px.

```text
            [logo]
       Lista de Tarefas

  ┌──────────────────────────┐
  │ Entrar                   │
  │                          │
  │ Usuário                  │
  │ [______________________] │
  │ Senha                    │
  │ [___________________ 👁] │
  │                          │
  │ [        Entrar        ] │
  │                          │
  │ Não tem conta? Criar     │
  │ conta                    │
  └──────────────────────────┘
```

O cadastro acrescenta a confirmação de senha e mostra, antes do botão, o aviso: "Guarde sua senha. Não é possível recuperá-la depois."

### Tarefas

O conteúdo fica em uma coluna com largura máxima de 720 px: formulário no topo e lista abaixo.

```text
  [logo] Lista de Tarefas                 maria   [Sair]
  ──────────────────────────────────────────────────────
  Minhas tarefas

  ┌────────────────────────────────────────────────────┐
  │ Título                                             │
  │ [________________________________________________] │
  │ Descrição (opcional)                               │
  │ [________________________________________________] │
  │ Situação                                           │
  │ [Pendente      ▾]                  [+ Adicionar]   │
  └────────────────────────────────────────────────────┘

  ┌────────────────────────────────────────────────────┐
  │ Comprar café                          [✎] [🗑]     │
  │ Dois pacotes, moagem média                         │
  │ (○ Pendente ▾)                                     │
  ├────────────────────────────────────────────────────┤
  │ Enviar relatório                      [✎] [🗑]     │
  │ (✓ Concluída ▾)                                    │
  └────────────────────────────────────────────────────┘
```

### Adaptação a telas pequenas

Abaixo de 600 px:

- a margem lateral passa de 24 para 16 px;
- os botões principais dos formulários ocupam toda a largura;
- o cabeçalho mostra só o ícone da logo, o nome do usuário e "Sair".

As telas devem funcionar a partir de 320 px de largura, sem rolagem horizontal. Títulos e descrições longos quebram em várias linhas e não são cortados.

## 8. Componentes

### Botão

| Tipo | Aparência | Uso |
|---|---|---|
| Principal | Fundo primário, texto branco | Uma ação por formulário: Entrar, Criar conta, Adicionar, Salvar |
| Secundário | Fundo branco, contorno de campo, texto principal | Cancelar, Sair |
| Perigo | Fundo de perigo, texto branco | Somente "Excluir", dentro do diálogo de confirmação |
| Ícone | Sem fundo, ícone secundário | Editar, Excluir e Mostrar senha |

Durante o envio, o botão fica desabilitado e o texto indica a ação: "Entrando…", "Adicionando…", "Salvando…", "Excluindo…".

### Campo

- O rótulo fica sempre visível, acima do campo. O texto interno (`placeholder`) não substitui o rótulo.
- O erro aparece abaixo do campo, com ícone e texto na cor de perigo, e o contorno do campo assume a mesma cor.
- A validação acontece no envio. Depois de um erro, o campo é revalidado enquanto o usuário corrige.
- Título e descrição mostram os caracteres restantes quando faltam 20 ou menos para o limite.

### Seletor de situação

- É um `<select>` nativo com a aparência da situação atual: cor, ícone e texto.
- Na lista, a mudança é gravada assim que o usuário escolhe a opção. Enquanto grava, o seletor fica desabilitado.
- Se a gravação falhar, a situação anterior volta, e o erro aparece no próprio item.

### Item da lista

- **Leitura:** título, descrição (se houver), situação e botões de editar e excluir. Os botões ficam sempre visíveis, porque não há cursor em telas de toque.
- **Edição:** título e descrição viram campos no mesmo lugar, com "Salvar" e "Cancelar". Só um item pode estar em edição por vez; enquanto isso, o botão Editar dos demais fica desabilitado.
- **Concluída:** o título usa a cor de texto secundário, sem riscado, para continuar fácil de ler.

### Diálogo de exclusão

- Título: "Excluir tarefa?"
- Texto: "“Comprar café” será excluída definitivamente."
- Botões: "Cancelar" e "Excluir". O foco inicial fica em "Cancelar".
- `Esc` equivale a cancelar.

### Estados da lista

| Estado | Apresentação |
|---|---|
| Carregando | "Carregando tarefas…" no lugar da lista |
| Vazia | "Você ainda não tem tarefas" e, abaixo, "Adicione a primeira no formulário acima." |
| Falha ao carregar | "Não foi possível carregar as tarefas." e botão "Tentar de novo" |

## 9. Mensagens

As mensagens dizem o que aconteceu e, quando possível, o que fazer. Não usam código de erro, culpa nem exclamação.

| Situação | Mensagem | Local |
|---|---|---|
| Conta criada | Conta criada. Faça o login. | Acima do formulário de login |
| Credenciais incorretas | Usuário ou senha inválidos | Acima do formulário de login |
| Sessão expirada | Sua sessão expirou. Entre novamente. | Acima do formulário de login |
| Usuário repetido | Este usuário já está em uso | Campo Usuário |
| Senhas diferentes | As senhas não conferem | Campo Confirmação de senha |
| Título vazio | Informe o título | Campo Título |
| Tarefa inexistente | Tarefa não encontrada | Item da lista |
| Falha de conexão ou do servidor | Não foi possível salvar. Tente de novo. | Formulário ou item afetado |

Adicionar, editar, excluir e mudar a situação não geram mensagem de sucesso visível, porque a própria lista mostra o resultado.

## 10. Acessibilidade

- Toda a interface funciona só com teclado, na ordem visual.
- O foco é visível em todos os controles: contorno de 2 px na cor primária, afastado 2 px do elemento.
- Cada campo tem um `<label>`. Erros são ligados ao campo por `aria-describedby`, e o campo recebe `aria-invalid`.
- Quando o envio falha por validação, o foco vai para o primeiro campo com erro.
- Erros gerais usam `role="alert"`. O resultado das ações na lista é anunciado a leitores de tela em uma região `aria-live="polite"`.
- O foco não se perde: após editar, volta ao botão Editar do item; após excluir, vai para o título "Minhas tarefas"; após adicionar, volta ao campo Título.
- O diálogo usa o elemento `<dialog>`, aberto com `showModal()`.
- As transições duram até 150 ms e são desativadas com `prefers-reduced-motion`.
- A página declara `lang="pt-BR"`.
- Os campos de login usam `autocomplete="username"` e `current-password`; os de cadastro, `username` e `new-password`.
