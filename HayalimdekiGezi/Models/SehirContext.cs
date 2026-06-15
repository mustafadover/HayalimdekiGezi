using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace HayalimdekiGezi.Models
{
    public class SehirContext : DbContext
    {
        public DbSet<Sehir> Sehirler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB; Database=HayalimdekiGezi; Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }         
        
    }
}
