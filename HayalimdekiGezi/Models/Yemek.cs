using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.Models
{
    public class Yemek
    {
        public int Id { get; set; }

        [Required]
        public string YemekAdi { get; set; } = null!;

        public string? Aciklama { get; set; }
                
        public string? ResimUrl { get; set; }

        // Hangi şehre ait olduğunu bağlamak için Foreign Key (İlişki)
        public int SehirId { get; set; }
        public Sehir? Sehir { get; set; }
    }
}