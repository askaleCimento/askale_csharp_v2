#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class ChatGroupDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string groupImg { get; set; } = null!;

    public string groupName { get; set; } = null!;

    public string userIds { get; set; } = null!;

}
