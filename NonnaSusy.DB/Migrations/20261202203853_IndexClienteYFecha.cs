using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NonnaSusy.DB.Migrations
{
    /// <inheritdoc />
    public partial class IndexClienteYFecha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteID_FechaPedido",
                table: "Pedidos",
                columns: new[] { "ClienteID", "FechaPedido" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pedidos_ClienteID_FechaPedido",
                table: "Pedidos");
        }
    }
}
