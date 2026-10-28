using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.ViewModels
{
    public class YerOnerisiOlusturViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen şehir seçin.")]
        public int SehirId { get; set; }

        [Required(ErrorMessage = "Yer adı gereklidir.")]
        [StringLength(100, ErrorMessage = "Yer adı 100 karakterden fazla olamaz.")]
        public string YerAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen yer hakkında bir açıklama girin.")]
        [StringLength(3000, ErrorMessage = "Açıklama 3000 karakterden fazla olamaz.")]
        public string Aciklama { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Adres 500 karakterden fazla olamaz.")]
        public string? Adres { get; set; }

        public IFormFile? Resim { get; set; }
    }
}