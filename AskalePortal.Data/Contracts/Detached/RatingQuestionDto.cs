#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class RatingQuestionDto
{
    public int Id { get; set; }

    public int ratingId { get; set; }

    public string title { get; set; } = null!;

    public int puanGorusGosterimi { get; set; }

    public int count { get; set; }

    public decimal average { get; set; }

    public DateTime createdDate { get; set; }

    public bool approval { get; set; }

    public bool enabled { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
