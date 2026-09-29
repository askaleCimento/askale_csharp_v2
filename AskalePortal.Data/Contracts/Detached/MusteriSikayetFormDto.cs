#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class MusteriSikayetFormDto
{
    public int Id { get; set; }

    public int categoryId { get; set; }

    public string title { get; set; } = null!;

    public string musteriKodu { get; set; } = null!;

    public string musteriAdi { get; set; } = null!;

    public int companyId { get; set; }

    public int sikayetTipiId { get; set; }

    public string malzemeTuru { get; set; } = null!;

    public decimal? malzemeMiktari { get; set; }

    public int userId { get; set; }

    public string musteriTemsilcisi { get; set; } = null!;

    public string musteriTel { get; set; } = null!;

    public string musteriEmail { get; set; } = null!;

    public bool enabled { get; set; }

    public string description { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
