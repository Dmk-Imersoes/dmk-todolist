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

## Publicar em produção (Coolify)

A produção roda no Coolify, a partir do arquivo [compose.coolify.yaml](compose.coolify.yaml). Os detalhes estão na seção 7 de [specs/architecture.md](specs/architecture.md).

1. No Coolify, crie um recurso a partir do repositório Git, com o tipo de build **Docker Compose**, a branch `main` e o arquivo `/compose.coolify.yaml`.
2. Em **Environment Variables**, cadastre as duas variáveis como segredo. Gere os valores na sua máquina:

   ```sh
   echo "MYSQL_PASSWORD=$(openssl rand -hex 24)"
   echo "Jwt__Chave=$(openssl rand -base64 32)"
   ```

   Não troque a `MYSQL_PASSWORD` depois da primeira publicação: o banco mantém a senha com que foi criado.

3. Informe os domínios dos serviços, com `https://`. O DNS deles deve apontar para o servidor do Coolify:
   - `frontend`: `https://fiaegui.website`
   - `backend`: `https://api.fiaegui.website:8080` (o `:8080` é a porta do contêiner; o acesso público é pela 443)
   - `mysql` e `migracoes` ficam sem domínio.
4. Clique em **Deploy**. O serviço `migracoes` aplica as migrations e termina; os outros ficam em execução.
5. Ative a publicação automática a cada push na `main` (GitHub App ou webhook do repositório).
6. Em **Scheduled Tasks**, crie o backup diário no serviço `mysql`, com a frequência `0 3 * * *` e o comando:

   ```sh
   sh -c 'mysqldump --no-tablespaces -utodolist -p"$MYSQL_PASSWORD" todolist > /var/lib/mysql/backup-$(date +%u).sql'
   ```

   Ficam guardados os backups dos últimos 7 dias, no volume do banco. Copie-os para fora do servidor periodicamente.

Ainda não há limite de tentativas de login. Inclua-o antes de abrir o sistema a outras pessoas.

## Testes

Os testes da API criam um MySQL temporário em contêiner, então o Docker precisa estar em execução:

```sh
cd backend
dotnet test
```
