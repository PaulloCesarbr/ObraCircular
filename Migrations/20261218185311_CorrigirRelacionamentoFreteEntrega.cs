using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObraCircular.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirRelacionamentoFreteEntrega : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entregas_Fretes_FreteId1",
                table: "Entregas");

            migrationBuilder.DropIndex(
                name: "IX_Entregas_FreteId1",
                table: "Entregas");

            migrationBuilder.DropColumn(
                name: "FreteId1",
                table: "Entregas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FreteId1",
                table: "Entregas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_FreteId1",
                table: "Entregas",
                column: "FreteId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Entregas_Fretes_FreteId1",
                table: "Entregas",
                column: "FreteId1",
                principalTable: "Fretes",
                principalColumn: "Id");
        }
    }
}
