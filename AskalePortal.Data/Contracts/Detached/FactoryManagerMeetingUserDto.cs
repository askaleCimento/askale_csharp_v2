#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class FactoryManagerMeetingUserDto
{
    public int Id { get; set; }

    public int dataOrder { get; set; }

    public string name { get; set; } = null!;

    public string title { get; set; } = null!;

    public string email { get; set; } = null!;

    public string mobile { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
