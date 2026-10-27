using System.ComponentModel.DataAnnotations;
namespace HayalimdekiGezi.Models

{
    public class Sehir
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Şehir adı boş geçilemez.")]
        public string? Adi { get; set; }
        public int PlakaKodu { get; set; }
        public string? ResimUrl { get; set; }
        public string? Aciklama { get; set; }
        public string? GezilecekYerler { get; set; }
        public string? MeshurYemekleri { get; set; }
        

    }
}
