using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstoqueWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LimiteDeProdutos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LimiteDeProdutos",
                table: "Categorias",
                type: "integer",
                nullable: false,
                defaultValue: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LimiteDeProdutos",
                table: "Categorias");
        }
    }
}
