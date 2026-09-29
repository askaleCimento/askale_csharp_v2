#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class PressAnnouncementDto
{
    public int Id { get; set; }

    public string title { get; set; } = null!;

    public string description { get; set; } = null!;

    public string imageUrl { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public int createdUserId { get; set; }

    public string createdByUserName { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public DateTime? newsDate { get; set; }

}
