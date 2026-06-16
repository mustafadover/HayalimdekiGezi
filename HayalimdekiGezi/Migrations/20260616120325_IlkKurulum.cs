using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           /* migrationBuilder.CreateTable(
                name: "Ilceler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SehirId = table.Column<int>(type: "int", nullable: false),
                    IlceKodu = table.Column<int>(type: "int", nullable: false),
                    IlceAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResimUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilceler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sehirler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Adi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlakaKodu = table.Column<int>(type: "int", nullable: false),
                    ResimUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GezilecekYerler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeshurYemekleri = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sehirler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ulasim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KalkisYeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VarisYeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MesafeKm = table.Column<int>(type: "int", nullable: false),
                    SureKisisel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SureUcak = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SureOtobus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SureVapur = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OrtalamaMaliyet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    KritikUyari = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SihirbazOnerisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ulasim", x => x.Id);
                }); */
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
           /* migrationBuilder.DropTable(
                name: "Ilceler");

            migrationBuilder.DropTable(
                name: "Sehirler");

            migrationBuilder.DropTable(
                name: "Ulasim"); */
        }
    }
}
