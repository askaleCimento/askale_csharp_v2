#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class MenuDto
{
    public int Id { get; set; }

    public int locationId { get; set; }

    public int topId { get; set; }

    public int dataOrder { get; set; }

    public string title { get; set; } = null!;

    public string link { get; set; } = null!;

    public string imageUrl { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
