#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class UserTelephoneTableDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string factoryInternal { get; set; } = null!;

    public string factoryNumber { get; set; } = null!;

    public string phoneNumber { get; set; } = null!;

    public string shortCode { get; set; } = null!;

    public int userId { get; set; }

    public bool? kvkkOnay { get; set; }

}
