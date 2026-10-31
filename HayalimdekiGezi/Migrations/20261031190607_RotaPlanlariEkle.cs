using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <inheritdoc />
    public partial class RotaPlanlariEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RotaPlanlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KalkisAdi = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    KalkisEnlem = table.Column<double>(type: "float", nullable: false),
                    KalkisBoylam = table.Column<double>(type: "float", nullable: false),
                    VarisAdi = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    VarisEnlem = table.Column<double>(type: "float", nullable: false),
                    VarisBoylam = table.Column<double>(type: "float", nullable: false),
                    DurakIdleriJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaylasimaAcik = table.Column<bool>(type: "bit", nullable: false),
                    PaylasimKodu = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RotaPlanlari", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RotaPlanlari");
        }
    }
}
