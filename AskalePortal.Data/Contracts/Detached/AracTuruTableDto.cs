#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class AracTuruTableDto
{
    public int Id { get; set; }

    public string AracTuru { get; set; } = null!;

    public bool status { get; set; }

}
