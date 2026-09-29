#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class EnerjiPiyasasiBolumlerTableDto
{
    public int Id { get; set; }

    public int companyId { get; set; }

    public string bolumAdi { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
