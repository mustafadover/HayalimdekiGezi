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
        public Sehir? Sehir { get; set; }
    }
}
