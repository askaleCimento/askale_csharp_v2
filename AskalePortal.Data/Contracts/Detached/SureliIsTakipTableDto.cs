#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class SureliIsTakipTableDto
{
    public int Id { get; set; }

    public int companyId { get; set; }

    public string isinTanimi { get; set; } = null!;

    public DateTime baslamaTarihi { get; set; }

    public DateTime terminTarihi { get; set; }

    public int mailSuresi { get; set; }

    public string takipSorumlusu { get; set; } = null!;

    public string muhattaplar { get; set; } = null!;

    public bool tamamlandi { get; set; }

    public string aciklama { get; set; } = null!;

    public int createdUserId { get; set; }

    public string mailIds { get; set; } = null!;

    public string files { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public bool? surekliMi { get; set; }

}
