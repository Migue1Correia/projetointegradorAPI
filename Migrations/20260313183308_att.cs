using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projetointegradorAPI.Migrations
{
    /// <inheritdoc />
    public partial class att : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Clientes");

            migrationBuilder.RenameColumn(
                name: "tipoUsuario",
                table: "Clientes",
                newName: "TipoUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TipoUsuario",
                table: "Clientes",
                newName: "tipoUsuario");

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
