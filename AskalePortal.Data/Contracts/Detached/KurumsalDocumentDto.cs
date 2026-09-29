#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class KurumsalDocumentDto
{
    public int Id { get; set; }

    public int? archiveId { get; set; }

    public Guid documentID { get; set; }

    public int topId { get; set; }

    public int typeId { get; set; }

    public string typeName { get; set; } = null!;

    public string title { get; set; } = null!;

    public string filename { get; set; } = null!;

    public int? fileSize { get; set; }

    public int createdUserId { get; set; }

    public string createdByUserName { get; set; } = null!;

    public DateTime createdDate { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
