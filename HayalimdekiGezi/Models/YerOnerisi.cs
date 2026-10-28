using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.Models
{
    public enum OneriDurumu
    {
        Beklemede = 0,
        Onaylandi = 1,
        Reddedildi = 2
    }
    public class YerOnerisi
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir şehir seçin.")]
        public int SehirId { get; set; }

        public Sehir? Sehir { get; set; }

        [Required(ErrorMessage = "Yer Adı gereklidir.")]
        [StringLength(100, ErrorMessage = "Yer Adı 100 karakterden fazla olamaz.")]
        public string YerAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen yer hakkında bir açıklama girin.")]
        [StringLength(3000, ErrorMessage = "Açıklama 3000 karakterden fazla olamaz.")]
        public string Aciklama { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Adres { get; set; }

        public string? ResimUrl { get; set; }

        [Required]
        public string KullaniciId { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.UtcNow;
                
        public OneriDurumu Durum { get; set; } = OneriDurumu.Beklemede;

        [StringLength(1000)]
        public string? YoneticiNotu { get; set; }
    }
}
