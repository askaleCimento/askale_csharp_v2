#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class AnnualLeaveDetailDto
{
    public int Id { get; set; }

    public Guid guid { get; set; }

    public int anuId { get; set; }

    public int? vekaletUserId { get; set; }

    public int userId { get; set; }

    public bool? approved { get; set; }

    public DateTime createdDate { get; set; }

    public bool isReplied { get; set; }

    public DateTime? replyDate { get; set; }

    public string description { get; set; } = null!;

    public int siraNo { get; set; }

    public bool enabled { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
