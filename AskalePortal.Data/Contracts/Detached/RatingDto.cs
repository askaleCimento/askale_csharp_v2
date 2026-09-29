#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class RatingDto
{
    public int Id { get; set; }

    public string title { get; set; } = null!;

    public string description { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public bool approval { get; set; }

    public bool enabled { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
