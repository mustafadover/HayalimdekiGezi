using HayalimdekiGezi.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HayalimdekiGezi.Migrations
{
    /// <summary>
    /// UlasimController'ın kullandığı UlasimIlce ve UlasimYemek ara tablolarını oluşturur.
    /// Bu tablolar geliştirme veritabanında elle oluşturulmuştu; yeni bir veritabanında
    /// da oluşmaları için eklendi. Tablo zaten varsa hiçbir şey yapmaz.
    /// </summary>
    [DbContext(typeof(VeritabaniContext))]
    [Migration("20261211180000_UlasimAraTablolari")]
    public partial class UlasimAraTablolari : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.UlasimIlce', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UlasimIlce (
        UlasimId INT NOT NULL,
        IlceId   INT NOT NULL,
        CONSTRAINT PK_UlasimIlce PRIMARY KEY (UlasimId, IlceId),
        CONSTRAINT FK_UlasimIlce_Ulasim FOREIGN KEY (UlasimId) REFERENCES dbo.Ulasim (Id) ON DELETE CASCADE,
        CONSTRAINT FK_UlasimIlce_Ilce   FOREIGN KEY (IlceId)   REFERENCES dbo.Ilceler (Id) ON DELETE CASCADE
    );
END");

            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.UlasimYemek', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UlasimYemek (
        UlasimId INT NOT NULL,
        YemekId  INT NOT NULL,
        CONSTRAINT PK_UlasimYemek PRIMARY KEY (UlasimId, YemekId),
        CONSTRAINT FK_UlasimYemek_Ulasim FOREIGN KEY (UlasimId) REFERENCES dbo.Ulasim (Id) ON DELETE CASCADE,
        CONSTRAINT FK_UlasimYemek_Yemek  FOREIGN KEY (YemekId)  REFERENCES dbo.Yemekler (Id) ON DELETE CASCADE
    );
END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS dbo.UlasimYemek;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS dbo.UlasimIlce;");
        }
    }
}
