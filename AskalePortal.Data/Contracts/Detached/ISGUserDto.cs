#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class ISGUserDto
{
    public int Id { get; set; }

    public int companyId { get; set; }

    public int userId { get; set; }

    public string planliBakimEmail { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
