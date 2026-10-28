using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <inheritdoc />
    public partial class IlceAdresEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Ilceler",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Ilceler");
        }
    }
}
