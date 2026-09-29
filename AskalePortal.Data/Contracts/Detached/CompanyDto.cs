#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class CompanyDto
{
    public int Id { get; set; }

    public string mandt { get; set; } = null!;

    public string spras { get; set; } = null!;

    public string vkorg { get; set; } = null!;

    public string vtext { get; set; } = null!;

    public string companySection { get; set; } = null!;

    public string imgUrl { get; set; } = null!;

    public string companyTitle { get; set; } = null!;

    public string companyLongName { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string companyShortName { get; set; } = null!;

    public int? companySectionId { get; set; }

}
