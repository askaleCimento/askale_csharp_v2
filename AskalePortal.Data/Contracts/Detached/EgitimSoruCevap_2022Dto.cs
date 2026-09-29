#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class EgitimSoruCevap_2022Dto
{
    public int Id { get; set; }

    public int userId { get; set; }

    public int soruId { get; set; }

    public string cevap { get; set; } = null!;

    public DateTime? createdDate { get; set; }

    public bool enabled { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
