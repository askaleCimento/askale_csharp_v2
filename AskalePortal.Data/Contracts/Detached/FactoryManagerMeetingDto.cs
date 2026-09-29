#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class FactoryManagerMeetingDto
{
    public int Id { get; set; }

    public string users { get; set; } = null!;

    public DateTime? meetingDate { get; set; }

    public string meetingPlace { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
