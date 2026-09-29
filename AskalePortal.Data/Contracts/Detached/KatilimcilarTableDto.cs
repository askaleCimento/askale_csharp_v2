#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class KatilimcilarTableDto
{
    public int KatilimcilarID { get; set; }

    public string Sirket { get; set; } = null!;

    public string Katilimcilar { get; set; } = null!;

    public string Bolumu { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool status { get; set; }

}
