using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <inheritdoc />
    public partial class IlceKonumEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Boylam",
                table: "Ilceler",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Enlem",
                table: "Ilceler",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Boylam",
                table: "Ilceler");

            migrationBuilder.DropColumn(
                name: "Enlem",
                table: "Ilceler");
        }
    }
}
