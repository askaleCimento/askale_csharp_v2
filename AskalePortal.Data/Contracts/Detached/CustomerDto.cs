#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class CustomerDto
{
    public int Id { get; set; }

    public string kunnr { get; set; } = null!;

    public string land1 { get; set; } = null!;

    public string name1 { get; set; } = null!;

    public string name2 { get; set; } = null!;

    public string stras { get; set; } = null!;

    public string ort01 { get; set; } = null!;

    public string pstlz { get; set; } = null!;

    public string regio { get; set; } = null!;

    public string stcd1 { get; set; } = null!;

    public string stcd2 { get; set; } = null!;

    public string telf1 { get; set; } = null!;

    public string telf2 { get; set; } = null!;

    public string telfx { get; set; } = null!;

    public string adrnr { get; set; } = null!;

    public DateTime? erdat { get; set; }

    public string ernam { get; set; } = null!;

    public string ktokd { get; set; } = null!;

    public string lifnr { get; set; } = null!;

    public string sperr { get; set; } = null!;

    public string spras { get; set; } = null!;

    public string sortl { get; set; } = null!;

    public string duefl { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
