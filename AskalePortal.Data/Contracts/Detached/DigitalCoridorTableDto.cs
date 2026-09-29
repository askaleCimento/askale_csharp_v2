#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class DigitalCoridorTableDto
{
    public int Id { get; set; }

    public string username { get; set; } = null!;

    public string location { get; set; } = null!;

    public int sectionId { get; set; }

    public string email { get; set; } = null!;

    public string user1 { get; set; } = null!;

    public string user2 { get; set; } = null!;

    public string user3 { get; set; } = null!;

    public string user4 { get; set; } = null!;

    public string user5 { get; set; } = null!;

    public string user6 { get; set; } = null!;

    public string user7 { get; set; } = null!;

    public string user8 { get; set; } = null!;

    public string user9 { get; set; } = null!;

    public string user10 { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public bool enabled { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
