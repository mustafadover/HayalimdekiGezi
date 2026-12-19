
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HayalimdekiGezi.Models; 

namespace HayalimdekiGezi.Data
{
    public class VeritabaniContext : IdentityDbContext
    {
        public VeritabaniContext(DbContextOptions<VeritabaniContext> options) : base(options) { }
                
        public DbSet<Sehir> Sehirler { get; set; }
        public DbSet<Ilce> Ilceler { get; set; }
        public DbSet<Ulasim> Ulasimlar { get; set; }

        //public DbSet<Uye> Uyeler { get; set; }
        public DbSet<Yemek> Yemekler { get; set; }
        public DbSet<YerOnerisi> YerOnerileri { get; set; }
        public DbSet<RotaPlani> RotaPlanlari { get; set; }
        public DbSet<IletisimMesaji> IletisimMesajlari { get; set; }

    }
}