using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.Models
{
    public class RotaPlani
    {
        public int Id { get; set; }

        [Required, StringLength(450)]
        public string KullaniciId { get; set; } = null!;

        [Required, StringLength(100)]
        public string Baslik { get; set; } = null!;

        [Required, StringLength(160)]
        public string KalkisAdi { get; set; } = null!;
        public double KalkisEnlem { get; set; }
        public double KalkisBoylam { get; set; }

        [Required, StringLength(160)]
        public string VarisAdi { get; set; } = null!;
        public double VarisEnlem { get; set; }
        public double VarisBoylam { get; set; }

        // Duraklar yalnızca Ilce kayıtlarının ID'lerini ve kullanıcı sırasını tutar.
        // Koordinatlar her rota hesabında Ilceler tablosundan okunur.
        [Required]
        public string DurakIdleriJson { get; set; } = "[]";

        public bool PaylasimaAcik { get; set; }

        [StringLength(64)]
        public string? PaylasimKodu { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}
