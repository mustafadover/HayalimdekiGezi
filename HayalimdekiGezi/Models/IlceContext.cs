using Microsoft.EntityFrameworkCore;

namespace HayalimdekiGezi.Models
{
    public class IlceContext : DbContext
    {
        public DbSet<Ilce> Ilceler { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB; Database=HayalimdekiGezi; Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
