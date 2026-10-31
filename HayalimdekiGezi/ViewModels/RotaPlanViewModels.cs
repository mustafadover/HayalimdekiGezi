using System.ComponentModel.DataAnnotations;

namespace HayalimdekiGezi.ViewModels
{
    public class RotaPlanKaydetVm
    {
        [Required, StringLength(100)] public string Baslik { get; set; } = "";
        [Required, StringLength(160)] public string KalkisAdi { get; set; } = "";
        [Required] public string KalkisEnlem { get; set; } = "";
        [Required] public string KalkisBoylam { get; set; } = "";
        [Required, StringLength(160)] public string VarisAdi { get; set; } = "";
        [Required] public string VarisEnlem { get; set; } = "";
        [Required] public string VarisBoylam { get; set; } = "";
        public int[] DurakIds { get; set; } = Array.Empty<int>();
    }

    public class RotaPlanSatiriVm
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = "";
        public string KalkisAdi { get; set; } = "";
        public string VarisAdi { get; set; } = "";
        public List<string> DurakAdlari { get; set; } = new();
        public bool PaylasimaAcik { get; set; }
        public string? PaylasimUrl { get; set; }
        public string DetayUrl { get; set; } = "";
        public DateTime GuncellenmeTarihi { get; set; }
    }

    public class PaylasilanRotaVm
    {
        public string Baslik { get; set; } = "";
        public string KalkisAdi { get; set; } = "";
        public string VarisAdi { get; set; } = "";
        public List<string> DurakAdlari { get; set; } = new();
        public int[] DurakIds { get; set; } = Array.Empty<int>();
        public bool Paylasilan { get; set; }
        public double KalkisEnlem { get; set; }
        public double KalkisBoylam { get; set; }
        public double VarisEnlem { get; set; }
        public double VarisBoylam { get; set; }
    }
}
