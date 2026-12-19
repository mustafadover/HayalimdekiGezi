using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.Models
{
    // Hakkında / İletişim sayfasındaki formdan gelen mesajlar
    public class IletisimMesaji
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Lütfen adınızı yazın.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Size dönebilmemiz için e-posta adresinizi yazın.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
        [StringLength(200)]
        public string Eposta { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Konu en fazla 150 karakter olabilir.")]
        public string? Konu { get; set; }

        [Required(ErrorMessage = "Lütfen mesajınızı yazın.")]
        [StringLength(3000, MinimumLength = 5, ErrorMessage = "Mesaj 5 ile 3000 karakter arasında olmalı.")]
        public string Mesaj { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.UtcNow;

        public bool Okundu { get; set; }
    }
}
