#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class EArsivFaturaDto
{
    public string ettn { get; set; } = null!;

    public string belgeNumarasi { get; set; } = null!;

    public DateTime? belgeTarihi { get; set; }

    public string belgeTuru { get; set; } = null!;

    public bool bittiMi { get; set; }

    public int? companyId { get; set; }

    public bool? enabled { get; set; }

    public int? iptalItiraz { get; set; }

    public string onayDurumu { get; set; } = null!;

    public string saticiUnvanAdSoyad { get; set; } = null!;

    public string saticiVknTckn { get; set; } = null!;

    public int? talepDurum { get; set; }

    public int? userId { get; set; }

    public DateTime? pullTime { get; set; }

}
