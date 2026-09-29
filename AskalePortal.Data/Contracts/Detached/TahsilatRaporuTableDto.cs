#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class TahsilatRaporuTableDto
{
    public int Id { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public bool enabled { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public string belnr { get; set; } = null!;

    public string blart { get; set; } = null!;

    public string budat { get; set; } = null!;

    public string bukrs { get; set; } = null!;

    public string buzei { get; set; } = null!;

    public decimal? dmbe2 { get; set; }

    public decimal? dmbe3 { get; set; }

    public decimal? dmbtr { get; set; }

    public string gjahr { get; set; } = null!;

    public string hkont { get; set; } = null!;

    public string hwae2 { get; set; } = null!;

    public string hwae3 { get; set; } = null!;

    public string hwaer { get; set; } = null!;

    public string kunnr { get; set; } = null!;

    public string lifnr { get; set; } = null!;

    public string name1 { get; set; } = null!;

    public string sgtxt { get; set; } = null!;

    public string shkzg { get; set; } = null!;

    public string waers { get; set; } = null!;

    public decimal? wrbtr { get; set; }

    public string zuonr { get; set; } = null!;

}
