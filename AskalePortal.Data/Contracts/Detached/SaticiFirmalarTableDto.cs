#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class SaticiFirmalarTableDto
{
    public int Id { get; set; }

    public int companyId { get; set; }

    public string firmaKodu { get; set; } = null!;

    public string firmaAdi { get; set; } = null!;

    public string iletisim { get; set; } = null!;

    public string yetkilisi { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
