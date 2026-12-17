# Casos de Uso: Lista de Tarefas

## 1. Visão geral

Sistema simples em que cada pessoa entra com usuário e senha e gerencia as próprias tarefas. Cadastro, consulta, edição, exclusão e mudança de situação das tarefas acontecem em uma única tela.

**Ator:** Usuário, a pessoa que possui uma conta no sistema. Não há perfil de administrador.

| Código | Caso de uso | Tela |
|---|---|---|
| UC01 | Criar conta | Cadastro |
| UC02 | Entrar no sistema | Login |
| UC03 | Cadastrar tarefa | Tarefas |
| UC04 | Consultar tarefas | Tarefas |
| UC05 | Alterar situação da tarefa | Tarefas |
| UC06 | Sair do sistema | Tarefas |
| UC07 | Editar tarefa | Tarefas |
| UC08 | Excluir tarefa | Tarefas |

### Fora do escopo

- E-mail no cadastro ou no login
- Recuperação ("esqueci a senha") e troca de senha
- Recuperação de tarefas excluídas
- Compartilhamento de tarefas entre usuários
- Prazos, prioridades, categorias, anexos e notificações

## 2. Dados

### Usuário

| Campo | Obrigatório | Regras |
|---|---|---|
| Usuário | Sim | 3 a 30 caracteres: letras sem acento, números, ponto, hífen ou sublinhado. Único, sem diferenciar maiúsculas de minúsculas |
| Senha | Sim | 8 a 64 caracteres |

### Tarefa

| Campo | Obrigatório | Regras |
|---|---|---|
| Título | Sim | 1 a 100 caracteres, desconsiderando espaços no início e no fim |
| Descrição | Não | Até 1000 caracteres |
| Situação | Sim | Pendente, Em andamento ou Concluída. Valor inicial: Pendente |
| Dono | Sim | Usuário logado, preenchido pelo sistema |
| Data de criação | Sim | Preenchida pelo sistema |

## 3. Regras de negócio

- **RN01:** Cada usuário vê e altera somente as próprias tarefas. O servidor valida isso em toda operação.
- **RN02:** A tela de tarefas e suas operações exigem usuário logado.
- **RN03:** A senha é armazenada somente como hash, com algoritmo próprio para senhas (por exemplo, Argon2 ou bcrypt), e nunca aparece em telas ou logs.
- **RN04:** A falha de login mostra sempre a mesma mensagem, sem indicar se o erro foi no usuário ou na senha.
- **RN05:** A situação pode mudar de qualquer valor para qualquer outro, inclusive para reabrir uma tarefa concluída.
- **RN06:** A exclusão de uma tarefa é definitiva e exige confirmação do usuário.

## 4. Casos de uso

### UC01: Criar conta

**Objetivo:** obter um usuário e uma senha para acessar o sistema.
**Pré-condição:** não estar logado.

**Fluxo principal**

1. Na tela de login, o usuário escolhe "Criar conta".
2. O sistema mostra os campos usuário, senha e confirmação de senha, com o aviso de que a senha não poderá ser recuperada.
3. O usuário preenche os campos e confirma.
4. O sistema valida os dados e cria a conta.
5. O sistema volta à tela de login com a mensagem "Conta criada. Faça o login."

**Fluxos de exceção**

- **E1. Usuário já existe (passo 4):** o sistema mostra "Este usuário já está em uso" e não cria a conta.
- **E2. Campo inválido (passo 4):** o sistema indica o campo e a regra não atendida.
- **E3. Senhas diferentes (passo 4):** o sistema mostra "As senhas não conferem".

**Critérios de aceite**

- Com "maria" já cadastrada, a tentativa de cadastrar "Maria" é recusada.
- Nenhuma senha aparece em texto puro no banco de dados.

### UC02: Entrar no sistema

**Objetivo:** acessar a própria lista de tarefas.
**Pré-condição:** possuir uma conta.

**Fluxo principal**

1. O usuário informa usuário e senha e escolhe "Entrar".
2. O sistema valida as credenciais e inicia a sessão.
3. O sistema abre a tela de tarefas (UC04).

**Fluxos de exceção**

- **E1. Credenciais incorretas (passo 2):** o sistema mostra "Usuário ou senha inválidos" e permanece na tela de login.
- **E2. Campo vazio (passo 1):** o sistema pede o preenchimento do campo.

**Critérios de aceite**

- Usuário inexistente e senha errada produzem a mesma mensagem.
- Quem tenta abrir a tela de tarefas sem login é levado à tela de login.
- A tela de login não oferece a opção "esqueci a senha".

### UC03: Cadastrar tarefa

**Objetivo:** registrar uma tarefa a ser feita.
**Pré-condição:** estar logado, na tela de tarefas.

**Fluxo principal**

1. O usuário preenche título, descrição (opcional) e situação, que já vem como Pendente.
2. O usuário escolhe "Adicionar".
3. O sistema valida os dados e grava a tarefa em nome do usuário logado.
4. O sistema mostra a nova tarefa na lista e limpa o formulário, sem sair da tela.

**Fluxos de exceção**

- **E1. Dados inválidos (passo 3):** o sistema indica o erro e mantém o que foi digitado.
- **E2. Sessão expirada (passo 3):** o sistema não grava a tarefa e leva o usuário à tela de login.

**Critérios de aceite**

- Uma tarefa só com título é gravada como Pendente.
- Um título só com espaços é recusado.
- A nova tarefa aparece no topo da lista.

### UC04: Consultar tarefas

**Objetivo:** ver as próprias tarefas e a situação de cada uma.
**Pré-condição:** estar logado.

**Fluxo principal**

1. O usuário acessa a tela de tarefas.
2. O sistema mostra o formulário de cadastro e a lista de tarefas do usuário, das mais recentes para as mais antigas.
3. Cada item da lista mostra título, descrição e situação.

**Fluxo alternativo**

- **A1. Nenhuma tarefa (passo 2):** o sistema mostra "Você ainda não tem tarefas" e mantém o formulário disponível.

**Critérios de aceite**

- Com tarefas de Maria e de João cadastradas, Maria vê somente as dela.
- Formulário e lista ficam na mesma tela.

### UC05: Alterar situação da tarefa

**Objetivo:** atualizar o andamento de uma tarefa.
**Pré-condição:** estar logado e ter ao menos uma tarefa na lista.

**Fluxo principal**

1. Na lista, o usuário escolhe a nova situação da tarefa.
2. O sistema verifica se a tarefa pertence ao usuário e grava a mudança.
3. O sistema mostra a nova situação na lista, sem sair da tela.

**Fluxos de exceção**

- **E1. Falha ao gravar (passo 2):** o sistema informa o erro e volta a mostrar a situação anterior.
- **E2. Tarefa inexistente ou de outro usuário (passo 2):** o sistema responde "Tarefa não encontrada" e não altera nada.
- **E3. Sessão expirada (passo 2):** o sistema não grava a mudança e leva o usuário à tela de login.

**Critérios de aceite**

- A nova situação permanece após recarregar a página.
- Uma tarefa Concluída pode voltar para Pendente.
- Uma requisição direta ao servidor para alterar a tarefa de outro usuário é recusada.

### UC06: Sair do sistema

**Objetivo:** encerrar a sessão.
**Pré-condição:** estar logado.

**Fluxo principal**

1. O usuário escolhe "Sair".
2. O sistema encerra a sessão e mostra a tela de login.

**Critério de aceite**

- Depois de sair, a tela de tarefas só abre com um novo login.

### UC07: Editar tarefa

**Objetivo:** corrigir ou completar o título e a descrição de uma tarefa.
**Pré-condição:** estar logado e ter ao menos uma tarefa na lista.

**Fluxo principal**

1. Na lista, o usuário escolhe "Editar" em uma tarefa.
2. O sistema permite alterar título e descrição na própria tela, já preenchidos com os valores atuais.
3. O usuário altera os campos e escolhe "Salvar".
4. O sistema valida os dados, verifica se a tarefa pertence ao usuário e grava a mudança.
5. O sistema mostra a tarefa atualizada, na mesma posição da lista.

**Fluxo alternativo**

- **A1. Cancelar (passo 3):** o usuário escolhe "Cancelar" e o sistema volta a mostrar os valores anteriores, sem gravar.

**Fluxos de exceção**

- **E1. Dados inválidos (passo 4):** o sistema indica o erro e mantém o que foi digitado.
- **E2. Tarefa inexistente ou de outro usuário (passo 4):** o sistema responde "Tarefa não encontrada" e não altera nada.
- **E3. Sessão expirada (passo 4):** o sistema não grava a mudança e leva o usuário à tela de login.

**Critérios de aceite**

- O novo título e a nova descrição permanecem após recarregar a página.
- Um título vazio ou só com espaços é recusado.
- Editar título ou descrição não muda a situação nem a data de criação.
- Tarefas em qualquer situação podem ser editadas.

### UC08: Excluir tarefa

**Objetivo:** remover uma tarefa da lista.
**Pré-condição:** estar logado e ter ao menos uma tarefa na lista.

**Fluxo principal**

1. Na lista, o usuário escolhe "Excluir" em uma tarefa.
2. O sistema mostra o título da tarefa e pede a confirmação, avisando que a exclusão é definitiva.
3. O usuário confirma.
4. O sistema verifica se a tarefa pertence ao usuário e a exclui.
5. O sistema retira a tarefa da lista, sem sair da tela.

**Fluxo alternativo**

- **A1. Cancelar (passo 3):** o usuário não confirma e a tarefa permanece na lista.

**Fluxos de exceção**

- **E1. Tarefa inexistente ou de outro usuário (passo 4):** o sistema responde "Tarefa não encontrada" e não exclui nada.
- **E2. Sessão expirada (passo 4):** o sistema não exclui a tarefa e leva o usuário à tela de login.

**Critérios de aceite**

- A tarefa excluída não reaparece após recarregar a página.
- Nenhuma tarefa é excluída sem confirmação.
- Uma requisição direta ao servidor para excluir a tarefa de outro usuário é recusada.

## 5. Decisões confirmadas

1. O próprio usuário cria sua conta (UC01).
2. As situações são Pendente, Em andamento e Concluída.
3. A descrição é opcional.
4. Tarefas podem ser editadas (UC07) e excluídas (UC08).
5. Quem esquece a senha perde o acesso à conta, pois não há recuperação nem administrador.
6. Os limites de tamanho dos campos são os da seção 2.
