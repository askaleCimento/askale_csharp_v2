#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class EducationQuestionsTableDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string dogruCevap { get; set; } = null!;

    public int? sectionId { get; set; }

    public string sikA { get; set; } = null!;

    public string sikB { get; set; } = null!;

    public string sikC { get; set; } = null!;

    public string sikD { get; set; } = null!;

    public string sikE { get; set; } = null!;

    public int? sira { get; set; }

    public bool sonSoruMu { get; set; }

    public string soru { get; set; } = null!;

}
