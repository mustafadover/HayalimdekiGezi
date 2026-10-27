using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <inheritdoc />
    public partial class UlasimIliskiEkleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UlasimId",
                table: "Yemekler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UlasimId",
                table: "Ilceler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Yemekler_UlasimId",
                table: "Yemekler",
                column: "UlasimId");

            migrationBuilder.CreateIndex(
                name: "IX_Ilceler_UlasimId",
                table: "Ilceler",
                column: "UlasimId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ilceler_Ulasim_UlasimId",
                table: "Ilceler",
                column: "UlasimId",
                principalTable: "Ulasim",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Yemekler_Ulasim_UlasimId",
                table: "Yemekler",
                column: "UlasimId",
                principalTable: "Ulasim",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ilceler_Ulasim_UlasimId",
                table: "Ilceler");

            migrationBuilder.DropForeignKey(
                name: "FK_Yemekler_Ulasim_UlasimId",
                table: "Yemekler");

            migrationBuilder.DropIndex(
                name: "IX_Yemekler_UlasimId",
                table: "Yemekler");

            migrationBuilder.DropIndex(
                name: "IX_Ilceler_UlasimId",
                table: "Ilceler");

            migrationBuilder.DropColumn(
                name: "UlasimId",
                table: "Yemekler");

            migrationBuilder.DropColumn(
                name: "UlasimId",
                table: "Ilceler");
        }
    }
}
