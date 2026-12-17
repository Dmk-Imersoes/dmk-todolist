using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace TodoList.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    usuario = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    senha_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tarefas",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    usuario_id = table.Column<long>(type: "bigint", nullable: false),
                    titulo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    situacao = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "PENDENTE"),
                    criada_em = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarefas", x => x.id);
                    table.CheckConstraint("ck_tarefas_situacao", "situacao IN ('PENDENTE', 'EM_ANDAMENTO', 'CONCLUIDA')");
                    table.CheckConstraint("ck_tarefas_titulo", "CHAR_LENGTH(TRIM(titulo)) > 0");
                    table.ForeignKey(
                        name: "fk_tarefas_usuarios",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_tarefas_usuario_criada_em",
                table: "tarefas",
                columns: new[] { "usuario_id", "criada_em" });

            migrationBuilder.CreateIndex(
                name: "uk_usuarios_usuario",
                table: "usuarios",
                column: "usuario",
                unique: true);

            // O provedor não gera collations. Sem isto, a unicidade de "maria" e "Maria" dependeria
            // do padrão do servidor.
            migrationBuilder.Sql("ALTER TABLE usuarios CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;");
            migrationBuilder.Sql("ALTER TABLE tarefas CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;");
            migrationBuilder.Sql(
                "ALTER TABLE tarefas MODIFY situacao VARCHAR(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_bin " +
                "NOT NULL DEFAULT 'PENDENTE';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tarefas");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
