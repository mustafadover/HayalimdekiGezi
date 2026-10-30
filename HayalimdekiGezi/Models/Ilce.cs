using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.Models
{
    public class Ilce
    {
        public int Id { get; set; }
        public int SehirId { get; set; }
        public int IlceKodu { get; set; }
        public string? IlceAdi { get; set; }
        public string? Aciklama { get; set; }
        public string? Adres { get; set; }
        public string? ResimUrl { get; set; }

        [Range(-90, 90, ErrorMessage = "Enlem -90 ile 90 arasında olmalıdır.")]
        public double? Enlem { get; set; }

        [Range(-180, 180, ErrorMessage = "Boylam -180 ile 180 arasında olmalıdır.")]
        public double? Boylam { get; set; }

        public Sehir? Sehir { get; set; }
    }
}