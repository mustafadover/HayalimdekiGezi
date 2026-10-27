using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HayalimdekiGezi.Models
{
    [Table("Ulasim")]
    public class Ulasim
    {
        // KULLANILMAYAN VE HATAYA SEBEP OLAN DB_CONTEXT VE CONSTRUCTOR KALDIRILDI!

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string KalkisYeri { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string VarisYeri { get; set; } = null!;

        [Required]
        public int MesafeKm { get; set; }

        [Required]
        [StringLength(50)]
        public string SureKisisel { get; set; } = null!;

        [StringLength(50)]
        public string? SureUcak { get; set; }

        [Required]
        [StringLength(50)]
        public string SureOtobus { get; set; } = null!;

        [StringLength(50)]
        public string? SureVapur { get; set; }

        [Required]
        [StringLength(10)]
        public string OrtalamaMaliyet { get; set; } = null!;

        [StringLength(500)]
        public string? KritikUyari { get; set; }

        public string? SihirbazOnerisi { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [NotMapped]
        public virtual ICollection<Ilce> Ilceler { get; set; } = new List<Ilce>();

        [NotMapped]
        public virtual ICollection<Yemek> Yemekler { get; set; } = new List<Yemek>();
    }
}