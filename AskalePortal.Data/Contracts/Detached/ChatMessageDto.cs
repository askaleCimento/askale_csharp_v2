#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class ChatMessageDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string content { get; set; } = null!;

    public int? idFrom { get; set; }

    public string idTo { get; set; } = null!;

    public string timestamp { get; set; } = null!;

    public int? type { get; set; }

    public int? chatGroupId { get; set; }

    public string fileNames { get; set; } = null!;

    public bool? isSent { get; set; }

}
