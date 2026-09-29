#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class HelpDeskDemandDto
{
    public int Id { get; set; }

    public string ticketNumber { get; set; } = null!;

    public int helpDeskTypeId { get; set; }

    public int helpDeskStatusId { get; set; }

    public int helpDeskCategoryId { get; set; }

    public int createdUserId { get; set; }

    public int createdByCompanyId { get; set; }

    public string createdByUserName { get; set; } = null!;

    public string notificationMails { get; set; } = null!;

    public int? assignedToHelpDeskRoleId { get; set; }

    public string internalNumber { get; set; } = null!;

    public string teamviewerId { get; set; } = null!;

    public string teamviewerPassword { get; set; } = null!;

    public string title { get; set; } = null!;

    public string description { get; set; } = null!;

    public string timeSpent { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public bool isClosed { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
