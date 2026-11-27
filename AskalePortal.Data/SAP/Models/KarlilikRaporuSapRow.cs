using SapNwRfc;

namespace AskalePortal.Data.SAP.Models
{
    public class KarlilikRaporuSapRow
    {
        [SapName("MUSTERIADI")]
        public string? MusteriAdi { get; set; }

        [SapName("URUN")]
        public string? Urun { get; set; }

        [SapName("BOLGE")]
        public string? Bolge { get; set; }

        [SapName("TONAJ")]
        public string? Tonaj { get; set; }

        [SapName("FIYAT")]
        public double Fiyat { get; set; }

        [SapName("FABRIKAADI")]
        public string? FabrikaAdi { get; set; }
    }
}
