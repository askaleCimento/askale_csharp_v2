#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class MusteriSikayetCategoryDto
{
    public int Id { get; set; }

    public string categoryName { get; set; } = null!;

    public int createdUserId { get; set; }

    public DateTime createdDate { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
