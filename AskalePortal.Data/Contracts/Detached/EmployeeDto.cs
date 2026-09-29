#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class EmployeeDto
{
    public int Id { get; set; }

    public string merni { get; set; } = null!;

    public string mandt { get; set; } = null!;

    public string pernr { get; set; } = null!;

    public string ename { get; set; } = null!;

    public string werks { get; set; } = null!;

    public string name1 { get; set; } = null!;

    public string btrtl { get; set; } = null!;

    public string btext { get; set; } = null!;

    public string persg { get; set; } = null!;

    public string pgtxt { get; set; } = null!;

    public string persk { get; set; } = null!;

    public string pktxt { get; set; } = null!;

    public string orgeh { get; set; } = null!;

    public string orgtx { get; set; } = null!;

    public string plans { get; set; } = null!;

    public string plstx { get; set; } = null!;

    public string stell { get; set; } = null!;

    public string stltx { get; set; } = null!;

    public string kostl { get; set; } = null!;

    public string cinsy { get; set; } = null!;

    public string sstxt { get; set; } = null!;

    public string waers { get; set; } = null!;

    public string schem { get; set; } = null!;

    public string bankl { get; set; } = null!;

    public string bankn { get; set; } = null!;

    public string iban { get; set; } = null!;

    public string slstext { get; set; } = null!;

    public string kidem { get; set; } = null!;

    public DateTime? eindt { get; set; }

    public DateTime? bdate { get; set; }

    public DateTime? fredt { get; set; }

    public string bldgr { get; set; } = null!;

    public string mrsta { get; set; } = null!;

    public string numch { get; set; } = null!;

    public string brplc { get; set; } = null!;

    public string adrfr { get; set; } = null!;

    public string stat2 { get; set; } = null!;

    public string statx { get; set; } = null!;

    public string sysuname { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public Guid? idEmployee { get; set; }

    public int? updatedUserId { get; set; }

}
