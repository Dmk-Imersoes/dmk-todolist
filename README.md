# Lista de Tarefas

Aplicação de lista de tarefas com API em .NET, front-end em React e banco MySQL. As especificações estão em [specs/](specs/).

**Situação atual:** todos os casos de uso da especificação (UC01 a UC08) estão implementados.

## Rodar tudo no Docker

Precisa só do Docker. Crie o `.env` a partir do `.env.example`, preencha a senha do banco e a chave do JWT e suba a aplicação:

```sh
docker compose up -d --build
```

Abra http://localhost:8080. As tabelas são criadas ou atualizadas automaticamente. Para parar, use `docker compose stop`. O comando `docker compose down -v` também apaga os dados.

As próximas seções são para desenvolver, com a API e o front-end rodando fora do Docker. O banco é o mesmo nos dois modos.

## Requisitos para desenvolvimento

- .NET SDK 10
- Node.js 22.12 ou mais recente
- Docker

## Primeira execução

Os comandos partem da raiz do projeto, em zsh ou bash.

1. Crie o `.env` a partir do exemplo e preencha a senha do banco e a chave do JWT:

   ```sh
   cp .env.example .env
   ```

2. Suba o banco e crie as tabelas:

   ```sh
   docker compose up -d --wait mysql
   set -a; source .env; set +a
   cd backend
   dotnet tool restore
   dotnet ef database update --project TodoList.Api
   ```

3. Instale as dependências do front-end:

   ```sh
   cd frontend
   npm install
   ```

## Uso diário

Com o banco no ar (`docker compose up -d --wait mysql`), use dois terminais:

```sh
# Terminal 1: API em http://localhost:5080
set -a; source .env; set +a
dotnet run --project backend/TodoList.Api
```

```sh
# Terminal 2: aplicação em http://localhost:5173
cd frontend
npm run dev
```

## Testes

Os testes da API criam um MySQL temporário em contêiner, então o Docker precisa estar em execução:

```sh
cd backend
dotnet test
```
