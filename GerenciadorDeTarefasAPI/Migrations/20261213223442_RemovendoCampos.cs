using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciadorDeTarefasAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemovendoCampos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Idade",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataDeCriacao",
                table: "Atividades",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataDeCadastro",
                table: "AspNetUsers",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                    name: "Titulo",
                    table: "Atividades",
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Area",
                    table: "Atividades",
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Descricao",
                    table: "Atividades",
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Detalhes",
                    table: "Atividades",
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Nome",
                    table: "AspNetUsers",
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Sobrenome",
                    table: "AspNetUsers",
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)"
                );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DataDeCriacao",
                table: "Atividades",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataDeCadastro",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<int>(
                name: "Idade",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                    name: "Titulo",
                    table: "Atividades",
                    type: "nvarchar(max)",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(100)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Area",
                    table: "Atividades",
                    type: "nvarchar(max)",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(50)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Descricao",
                    table: "Atividades",
                    type: "nvarchar(max)",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(500)"
                );  

            migrationBuilder.AlterColumn<string>(
                    name: "Detalhes",
                    table: "Atividades",
                    type: "nvarchar(max)",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(1000)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Nome",
                    table: "AspNetUsers",
                    type: "nvarchar(max)",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(100)"
                );

            migrationBuilder.AlterColumn<string>(
                    name: "Sobrenome",
                    table: "AspNetUsers",
                    type: "nvarchar(max)",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(100)"
                );
        }
    }
}
