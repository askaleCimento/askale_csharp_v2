#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class TransferPaymentKalemSAPTableDto
{
    public int Id { get; set; }

    public int currentStateId { get; set; }

    public int currentUserId { get; set; }

    public string henum { get; set; } = null!;

    public string posnr { get; set; } = null!;

    public string firma { get; set; } = null!;

    public string lifnr { get; set; } = null!;

    public string banka { get; set; } = null!;

    public string bankl { get; set; } = null!;

    public string brnch { get; set; } = null!;

    public string bankn { get; set; } = null!;

    public string iban { get; set; } = null!;

    public string wrbtr { get; set; } = null!;

    public string waerk { get; set; } = null!;

    public string aciklama { get; set; } = null!;

    public bool? approval { get; set; }

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

    public int? transferPaymentSAP { get; set; }

}
