#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class AccountPaymentSAPTableDto
{
    public string oenum { get; set; } = null!;

    public string cpudt { get; set; } = null!;

    public string cputm { get; set; } = null!;

    public string usnam { get; set; } = null!;

    public string aedat { get; set; } = null!;

    public string aeuhr { get; set; } = null!;

    public string aenam { get; set; } = null!;

    public string bukrs { get; set; } = null!;

    public string hkont { get; set; } = null!;

    public string kurumKodu { get; set; } = null!;

    public string SubeKodu { get; set; } = null!;

    public string name1 { get; set; } = null!;

    public string unva1 { get; set; } = null!;

    public string name2 { get; set; } = null!;

    public string unva2 { get; set; } = null!;

    public string bstat { get; set; } = null!;

    public string belnr { get; set; } = null!;

    public string gjahr { get; set; } = null!;

    public string zsayino { get; set; } = null!;

    public string znot { get; set; } = null!;

    public string bankl { get; set; } = null!;

    public string bankn { get; set; } = null!;

    public string iban { get; set; } = null!;

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public DateTime? updateDate { get; set; }

    public int? createdUserId { get; set; }

    public int? updatedUserId { get; set; }

}
