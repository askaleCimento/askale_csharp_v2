#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class ActiveProcessDto
{
    public int Id { get; set; }

    public int approvalProcessId { get; set; }

    public int currentStateId { get; set; }

    public int currentUserId { get; set; }

    public int? userVekaletId { get; set; }

    public string dagitimKanali { get; set; } = null!;

    public string relatedData { get; set; } = null!;

    public string relatedDataId { get; set; } = null!;

    public string relatedDataDesc { get; set; } = null!;

    public string relatedDataPrimary { get; set; } = null!;

    public string relatedDataPrimaryId { get; set; } = null!;

    public string relatedDataPrimaryDesc { get; set; } = null!;

    public string relatedColumn { get; set; } = null!;

    public string dataType { get; set; } = null!;

    public string oldValue { get; set; } = null!;

    public string newValue { get; set; } = null!;

    public string description { get; set; } = null!;

    public string customFields { get; set; } = null!;

    public int createdUserId { get; set; }

    public DateTime createdDate { get; set; }

    public bool enabled { get; set; }

    public string disaprovecondition { get; set; } = null!;

    public int? oncekiArtirim { get; set; }

    public string? belgeTutari { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public double avg_days { get; set; }

    public double avg_vade { get; set; }

}
