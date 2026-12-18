# Arquitetura: Lista de Tarefas

Define como o sistema descrito em [caso-usos.md](caso-usos.md) será construído.

## 1. Visão geral

O sistema tem três partes: um front-end em React, uma API em .NET e um banco de dados MySQL. O front-end acessa os dados somente pela API, e a API identifica o usuário por um token JWT.

Em produção, o sistema roda em um servidor gerenciado pelo Coolify (seção 7).

```mermaid
flowchart LR
    U[Navegador<br/>React] -->|HTTPS / JSON<br/>JWT em cookie| P[Proxy do Coolify<br/>Traefik]
    P -->|HTTP| N[Nginx<br/>front-end]
    N -->|/api| A[API<br/>ASP.NET Core]
    A -->|Entity Framework Core| B[(MySQL)]
```

## 2. Tecnologias

| Parte | Tecnologia |
|---|---|
| Front-end | React com TypeScript e Vite |
| API | ASP.NET Core Web API em .NET 10 (LTS) |
| Acesso a dados | Entity Framework Core, com migrations |
| Banco de dados | MySQL 8.4 (LTS) |
| Autenticação | JWT |
| Testes da API | xUnit |
| Contêineres | Docker e Docker Compose |
| Produção | Coolify, com o Traefik como proxy e certificados Let's Encrypt |

O provedor do Entity Framework Core é o `MySql.EntityFrameworkCore`, da Oracle, porque o Pomelo ainda não tem versão para o EF Core 10. Ele ignora a configuração de collation, que por isso é definida com SQL nas migrations.

## 3. Estrutura do repositório

```text
todolist/
├── specs/                Especificações
├── compose.yaml          Aplicação completa para uso local
├── compose.coolify.yaml  Aplicação em produção, usada pelo Coolify
├── backend/
│   ├── TodoList.Api/
│   │   ├── Controllers/   Rotas e respostas HTTP
│   │   ├── Services/      Regras de negócio
│   │   ├── Data/          DbContext e migrations
│   │   ├── Models/        Entidades
│   │   └── Dtos/          Dados de entrada e saída
│   └── TodoList.Tests/
└── frontend/
    └── src/
        ├── pages/         Login, Cadastro e Tarefas
        ├── components/    Formulário, lista e item de tarefa
        └── services/      Chamadas à API
```

A API é um único projeto. Os controllers chamam os services, e os services usam o DbContext diretamente, sem camada de repositório, porque o domínio tem só duas entidades.

## 4. Banco de dados

O banco tem duas tabelas, `usuarios` e `tarefas`. Colunas, restrições, índices e script SQL estão em [data-modeling.md](data-modeling.md).

## 5. API

| Método e rota | Caso de uso | Exige login | Sucesso | Erros específicos |
|---|---|---|---|---|
| `POST /api/usuarios` | UC01 | Não | 201 | 400, 409 (usuário já existe) |
| `POST /api/auth/login` | UC02 | Não | 204 | 400, 401 |
| `GET /api/auth/me` | UC02 | Sim | 200 | |
| `POST /api/auth/logout` | UC06 | Não | 204 | |
| `GET /api/tarefas` | UC04 | Sim | 200 | |
| `POST /api/tarefas` | UC03 | Sim | 201 | 400 |
| `PUT /api/tarefas/{id}` | UC07 | Sim | 200 | 400, 404 |
| `PATCH /api/tarefas/{id}/situacao` | UC05 | Sim | 200 | 400, 404 |
| `DELETE /api/tarefas/{id}` | UC08 | Sim | 204 | 404 |

- Toda rota que exige login responde 401 quando o token falta, é inválido ou expirou. O front-end então mostra a tela de login.
- Os erros seguem o formato `ProblemDetails`, padrão do ASP.NET Core.
- `GET /api/auth/me` devolve o nome do usuário logado. O front-end usa essa rota ao abrir, para saber se há sessão ativa.
- `PUT` altera somente título e descrição. A situação muda somente pelo `PATCH`.

Exemplo de tarefa devolvida pela API:

```json
{
  "id": 42,
  "titulo": "Comprar café",
  "descricao": null,
  "situacao": "PENDENTE",
  "criadaEm": "2026-12-17T12:30:00Z"
}
```

## 6. Segurança

### Autenticação com JWT

1. O usuário envia usuário e senha para `POST /api/auth/login`.
2. A API confere a senha, gera o JWT e o devolve em um cookie.
3. O navegador envia o cookie automaticamente em cada requisição.
4. A API valida assinatura, emissor, audiência e validade do token antes de atender às rotas protegidas.

| Item | Definição |
|---|---|
| Assinatura | HMAC SHA-256 (HS256) |
| Conteúdo | `sub` (id do usuário), `iss`, `aud`, `iat` e `exp` |
| Validade | 8 horas, sem renovação; depois disso, é preciso entrar de novo |
| Transporte | Cookie `HttpOnly`, `Secure` e `SameSite=Strict`; em desenvolvimento, sem `Secure`, porque o acesso local usa HTTP. Em produção, a API roda com `ASPNETCORE_ENVIRONMENT=Production`, o que liga o `Secure` |

O cookie `HttpOnly` impede que scripts da página leiam o token, o que não ocorreria com `localStorage`. O `SameSite=Strict` impede que outros sites façam requisições usando a sessão do usuário.

O logout apaga o cookie. Como a API não guarda os tokens emitidos, um token copiado antes do logout continua válido até expirar.

### Demais regras

- **Isolamento dos dados (RN01):** o id do usuário vem sempre do token, nunca da requisição. Toda consulta de tarefa filtra por `usuario_id`, e a tarefa de outro usuário resulta em 404.
- **Senhas (RN03):** o hash usa o `PasswordHasher` do ASP.NET Core (PBKDF2 com salt). Senhas não são registradas em logs.
- **Validação:** a API valida todos os campos, mesmo os já validados no front-end.
- **Segredos:** a chave do JWT, com no mínimo 256 bits aleatórios, e a senha do banco ficam em variáveis de ambiente, fora do repositório. Em produção, são cadastradas no Coolify (seção 7).

## 7. Execução

### Ambientes

| Ambiente | Como sobe | Endereço |
|---|---|---|
| Desenvolvimento | API com `dotnet run` e front-end com `npm run dev`; o proxy do Vite encaminha `/api` para a API local | `http://localhost:5173` |
| Local completo | `compose.yaml`, com um Nginx que entrega o front-end e encaminha `/api` para a API | `http://localhost:8080` |
| Produção | Coolify, a partir do `compose.coolify.yaml` | `https://fiaegui.website`, e a API também em `https://api.fiaegui.website` |

Nos três ambientes, front-end e API respondem no mesmo endereço, com `/api` encaminhado para a API. Por isso o cookie funciona sem configuração de CORS.

A estrutura do banco é criada e alterada somente por migrations, aplicadas por um contêiner próprio (`migracoes`) antes de a API iniciar.

### Produção com Coolify

A aplicação é um recurso do Coolify do tipo **Docker Compose**, ligado ao repositório Git.

| Item | Definição |
|---|---|
| Origem | Branch `main`, arquivo `compose.coolify.yaml` |
| Publicação | Automática a cada push na `main`, por webhook; também pode ser disparada pelo painel |
| Domínios | `fiaegui.website` no serviço `frontend` (porta 80 do contêiner) e `api.fiaegui.website` no serviço `backend` (porta 8080). O painel do Coolify fica em `infra.fiaegui.website` |
| HTTPS | O Traefik do Coolify obtém o certificado no Let's Encrypt e redireciona HTTP para HTTPS |
| Portas | Nenhum serviço publica porta no servidor. `frontend` e `backend` recebem tráfego somente pelo Traefik |
| Rede | O MySQL fica somente na rede interna do Compose; o Nginx alcança a API pelo nome `backend` |
| Dados | O MySQL grava em um volume nomeado, mantido entre publicações |

O front-end continua chamando a API pelo caminho `/api` do próprio domínio, e não pelo `api.fiaegui.website`. Assim o cookie é do mesmo endereço das telas e não há CORS. O domínio da API serve ao acesso direto às rotas, como `https://api.fiaegui.website/api/tarefas`; o cookie obtido em um domínio não vale no outro.

O `compose.coolify.yaml` é independente do `compose.yaml` e difere dele nestes pontos:

- não publica portas, nem a do MySQL;
- define `ASPNETCORE_ENVIRONMENT: Production` na API e nas migrations;
- usa `restart: unless-stopped` no MySQL, na API e no front-end;
- marca o serviço `migracoes` com `exclude_from_hc: true` e `restart: "no"`, porque ele termina após aplicar as migrations: não deve ser tratado pelo Coolify como falha nem reiniciado, senão a API nunca sobe;
- mantém os `healthcheck` e os `depends_on`, para que a ordem seja MySQL saudável, migrations concluídas, API e front-end.

**Variáveis de ambiente** cadastradas no Coolify, marcadas como segredo:

| Variável | Conteúdo |
|---|---|
| `MYSQL_PASSWORD` | Senha do usuário `todolist` do MySQL, gerada com `openssl rand -hex 24` |
| `Jwt__Chave` | Chave do JWT, gerada com `openssl rand -base64 32` |

O compose monta a conexão com o banco a partir de `MYSQL_PASSWORD` e recusa subir sem as duas variáveis. A senha do MySQL não deve ser trocada depois da primeira publicação, porque o banco mantém a senha com que o volume foi criado.

**Backup:** uma tarefa agendada do Coolify roda `mysqldump` no serviço `mysql` uma vez por dia. Os arquivos ficam no próprio servidor; copiá-los para outro local é responsabilidade de quem opera o servidor.

## 8. Testes

Os testes de integração da API usam um MySQL real e cobrem os critérios de aceite dos casos de uso. São prioritários:

- acesso às rotas protegidas sem token e com token expirado;
- leitura, edição, mudança de situação e exclusão de tarefa de outro usuário;
- cadastro de usuário repetido com diferença apenas de maiúsculas e minúsculas.

## 9. Limitações conhecidas

- Não há limite de tentativas de login. É recomendável incluí-lo antes de expor o sistema na internet.
- A lista traz todas as tarefas do usuário, sem paginação.
- O MySQL roda no mesmo servidor que a aplicação, e o backup diário também fica nele. A perda do servidor leva os dados que não tiverem sido copiados para fora.
