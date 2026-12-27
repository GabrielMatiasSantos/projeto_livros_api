using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace livros_api.Migrations
{
    /// <inheritdoc />
    public partial class livrosDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_administradores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    SenhaHash = table.Column<string>(type: "CHAR(64)", nullable: false),
                    Salt = table.Column<byte[]>(type: "BINARY(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_administradores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tb_autores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "VARCHAR(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_autores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tb_editoras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "VARCHAR(30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_editoras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tb_livros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "VARCHAR(30)", nullable: false),
                    AutorFk = table.Column<int>(type: "int", nullable: false),
                    DataPublicacao = table.Column<DateOnly>(type: "DATE", nullable: false),
                    EditoraFk = table.Column<int>(type: "int", nullable: false),
                    Categoria = table.Column<int>(type: "INT", nullable: false),
                    Idioma = table.Column<int>(type: "INT", nullable: false),
                    Descricao = table.Column<string>(type: "VARCHAR(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_livros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tb_livros_tb_autores_AutorFk",
                        column: x => x.AutorFk,
                        principalTable: "tb_autores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb_livros_tb_editoras_EditoraFk",
                        column: x => x.EditoraFk,
                        principalTable: "tb_editoras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_livros_AutorFk",
                table: "tb_livros",
                column: "AutorFk");

            migrationBuilder.CreateIndex(
                name: "IX_tb_livros_EditoraFk",
                table: "tb_livros",
                column: "EditoraFk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_administradores");

            migrationBuilder.DropTable(
                name: "tb_livros");

            migrationBuilder.DropTable(
                name: "tb_autores");

            migrationBuilder.DropTable(
                name: "tb_editoras");
        }
    }
}
