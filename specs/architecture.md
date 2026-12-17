# Arquitetura: Lista de Tarefas

Define como o sistema descrito em [caso-usos.md](caso-usos.md) será construído.

## 1. Visão geral

O sistema tem três partes: um front-end em React, uma API em .NET e um banco de dados MySQL. O front-end acessa os dados somente pela API, e a API identifica o usuário por um token JWT.

```mermaid
flowchart LR
    U[Navegador<br/>React] -->|HTTPS / JSON<br/>JWT em cookie| A[API<br/>ASP.NET Core]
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

O provedor do Entity Framework Core é o `MySql.EntityFrameworkCore`, da Oracle, porque o Pomelo ainda não tem versão para o EF Core 10. Ele ignora a configuração de collation, que por isso é definida com SQL nas migrations.

## 3. Estrutura do repositório

```text
todolist/
├── specs/            Especificações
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
| Transporte | Cookie `HttpOnly`, `Secure` e `SameSite=Strict`; em desenvolvimento, sem `Secure`, porque o acesso local usa HTTP |

O cookie `HttpOnly` impede que scripts da página leiam o token, o que não ocorreria com `localStorage`. O `SameSite=Strict` impede que outros sites façam requisições usando a sessão do usuário.

O logout apaga o cookie. Como a API não guarda os tokens emitidos, um token copiado antes do logout continua válido até expirar.

### Demais regras

- **Isolamento dos dados (RN01):** o id do usuário vem sempre do token, nunca da requisição. Toda consulta de tarefa filtra por `usuario_id`, e a tarefa de outro usuário resulta em 404.
- **Senhas (RN03):** o hash usa o `PasswordHasher` do ASP.NET Core (PBKDF2 com salt). Senhas não são registradas em logs.
- **Validação:** a API valida todos os campos, mesmo os já validados no front-end.
- **Segredos:** a chave do JWT, com no mínimo 256 bits aleatórios, e a conexão com o banco ficam em variáveis de ambiente, fora do repositório.

## 7. Execução

- **Produção:** front-end e API ficam no mesmo domínio, com um proxy reverso que envia `/api` para a API. O acesso é feito por HTTPS. Com isso, o cookie funciona sem configuração de CORS.
- **Desenvolvimento:** o proxy do Vite encaminha `/api` para a API local, reproduzindo o mesmo arranjo.
- **Docker Compose:** sobe a aplicação completa para uso local, em `http://localhost:8080`. Um Nginx entrega o front-end e encaminha `/api` para a API, que não fica exposta fora do Docker. As migrations são aplicadas por um contêiner próprio antes de a API iniciar.
- **Banco:** a estrutura é criada e alterada somente por migrations.

## 8. Testes

Os testes de integração da API usam um MySQL real e cobrem os critérios de aceite dos casos de uso. São prioritários:

- acesso às rotas protegidas sem token e com token expirado;
- leitura, edição, mudança de situação e exclusão de tarefa de outro usuário;
- cadastro de usuário repetido com diferença apenas de maiúsculas e minúsculas.

## 9. Limitações conhecidas

- Não há limite de tentativas de login. É recomendável incluí-lo antes de expor o sistema na internet.
- A lista traz todas as tarefas do usuário, sem paginação.
