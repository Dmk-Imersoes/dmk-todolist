# Modelagem de Dados: Lista de Tarefas

Define as tabelas necessárias para os casos de uso descritos em [caso-usos.md](caso-usos.md). O banco é MySQL 8.4, conforme [architecture.md](architecture.md).

## 1. Modelo

Bastam duas tabelas. Um usuário possui nenhuma, uma ou várias tarefas, e cada tarefa pertence a exatamente um usuário.

```mermaid
erDiagram
    usuarios ||--o{ tarefas : possui

    usuarios {
        BIGINT id PK
        VARCHAR(30) usuario UK
        VARCHAR(255) senha_hash
    }

    tarefas {
        BIGINT id PK
        BIGINT usuario_id FK
        VARCHAR(100) titulo
        VARCHAR(1000) descricao "opcional"
        VARCHAR(20) situacao
        DATETIME(6) criada_em "UTC"
    }
```

## 2. Dicionário de dados

### Tabela `usuarios`

| Coluna | Tipo | Nulo | Descrição |
|---|---|---|---|
| `id` | BIGINT | Não | Chave primária, autoincremento |
| `usuario` | VARCHAR(30) | Não | Nome usado no login, único |
| `senha_hash` | VARCHAR(255) | Não | Hash da senha, com salt e parâmetros incluídos no próprio valor |

### Tabela `tarefas`

| Coluna | Tipo | Nulo | Descrição |
|---|---|---|---|
| `id` | BIGINT | Não | Chave primária, autoincremento |
| `usuario_id` | BIGINT | Não | Dono da tarefa, referência a `usuarios.id` |
| `titulo` | VARCHAR(100) | Não | Título, gravado sem espaços no início e no fim |
| `descricao` | VARCHAR(1000) | Sim | Descrição; quando não informada, é gravada como `NULL` |
| `situacao` | VARCHAR(20) | Não | Situação atual; o valor padrão é `PENDENTE` |
| `criada_em` | DATETIME(6) | Não | Data e hora de criação em UTC, preenchida pela API |

Valores de `situacao`:

| Valor no banco | Texto na tela |
|---|---|
| `PENDENTE` | Pendente |
| `EM_ANDAMENTO` | Em andamento |
| `CONCLUIDA` | Concluída |

## 3. Restrições e índices

| Nome | Tabela | Definição | Finalidade |
|---|---|---|---|
| `uk_usuarios_usuario` | `usuarios` | Único em `usuario` | Impede nomes repetidos e atende à busca do login |
| `fk_tarefas_usuarios` | `tarefas` | `usuario_id` → `usuarios.id` | Garante que toda tarefa tenha um dono existente |
| `ck_tarefas_titulo` | `tarefas` | Título não vazio | Recusa título vazio ou só com espaços |
| `ck_tarefas_situacao` | `tarefas` | Um dos três valores | Recusa situação desconhecida |
| `ix_tarefas_usuario_criada_em` | `tarefas` | `usuario_id`, `criada_em` | Atende à consulta da lista e à chave estrangeira |

As demais regras de preenchimento, como o tamanho mínimo e os caracteres aceitos no nome de usuário, são validadas pela API. O tamanho da senha também, pois o banco recebe apenas o hash.

## 4. Script de referência

As migrations do Entity Framework Core criam a estrutura. O script abaixo mostra o resultado esperado e não deve ser executado em paralelo a elas.

```sql
CREATE TABLE usuarios (
    id         BIGINT       NOT NULL AUTO_INCREMENT,
    usuario    VARCHAR(30)  NOT NULL,
    senha_hash VARCHAR(255) NOT NULL,
    CONSTRAINT pk_usuarios PRIMARY KEY (id),
    CONSTRAINT uk_usuarios_usuario UNIQUE (usuario)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE tarefas (
    id         BIGINT        NOT NULL AUTO_INCREMENT,
    usuario_id BIGINT        NOT NULL,
    titulo     VARCHAR(100)  NOT NULL,
    descricao  VARCHAR(1000) NULL,
    situacao   VARCHAR(20)   CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_bin
                             NOT NULL DEFAULT 'PENDENTE',
    criada_em  DATETIME(6)   NOT NULL,
    CONSTRAINT pk_tarefas PRIMARY KEY (id),
    CONSTRAINT fk_tarefas_usuarios FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON DELETE RESTRICT,
    CONSTRAINT ck_tarefas_titulo CHECK (CHAR_LENGTH(TRIM(titulo)) > 0),
    CONSTRAINT ck_tarefas_situacao
        CHECK (situacao IN ('PENDENTE', 'EM_ANDAMENTO', 'CONCLUIDA')),
    INDEX ix_tarefas_usuario_criada_em (usuario_id, criada_em)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_0900_ai_ci;
```

## 5. Uso por caso de uso

| Caso de uso | Operação no banco |
|---|---|
| UC01: Criar conta | `INSERT` em `usuarios` |
| UC02: Entrar no sistema | `SELECT` em `usuarios` por `usuario` |
| UC03: Cadastrar tarefa | `INSERT` em `tarefas` |
| UC04: Consultar tarefas | `SELECT` em `tarefas` por `usuario_id`, com `ORDER BY criada_em DESC, id DESC` |
| UC05: Alterar situação | `UPDATE` de `situacao` por `id` e `usuario_id` |
| UC06: Sair do sistema | Nenhuma; a sessão fica no token JWT |
| UC07: Editar tarefa | `UPDATE` de `titulo` e `descricao` por `id` e `usuario_id` |
| UC08: Excluir tarefa | `DELETE` por `id` e `usuario_id` |

O filtro por `usuario_id` nas operações de tarefa garante que cada usuário acesse somente as próprias (RN01).

## 6. Decisões de modelagem

- **Nome de usuário sem diferenciar maiúsculas:** a collation `utf8mb4_0900_ai_ci` faz o índice único tratar "maria" e "Maria" como o mesmo nome. Na criação de conta, a API deve tratar a violação desse índice como "usuário já existe", porque dois cadastros simultâneos podem passar pela verificação prévia.
- **Situação como texto com `CHECK`:** são três valores fixos, sem cadastro próprio, o que dispensa uma tabela de situações. A collation binária da coluna aceita somente a grafia exata.
- **Exclusão física:** a exclusão é definitiva (RN06), então o registro é removido, sem coluna de "excluído".
- **Sem tabela de sessões:** a API valida o JWT sem consultar o banco.
- **`ON DELETE RESTRICT`:** nenhum caso de uso exclui contas. A restrição impede que a remoção manual de um usuário apague as tarefas dele por engano.
