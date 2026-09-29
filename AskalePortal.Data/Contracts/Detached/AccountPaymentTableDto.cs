#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class AccountPaymentTableDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public int accountTypeId { get; set; }

    public string aciklama { get; set; } = null!;

    public string aliciAdiSoyadi { get; set; } = null!;

    public string aliciBanka { get; set; } = null!;

    public string aliciHesapNo { get; set; } = null!;

    public string aliciSube { get; set; } = null!;

    public string dosyaAdi { get; set; } = null!;

    public decimal? eftTutari { get; set; }

    public string kurumHesapNo { get; set; } = null!;

    public string kurumKodu { get; set; } = null!;

    public DateTime? odemeTarihi { get; set; }

    public string paraBirimi { get; set; } = null!;

    public string subeKodu { get; set; } = null!;

    public string vergiTcNo { get; set; } = null!;

}
