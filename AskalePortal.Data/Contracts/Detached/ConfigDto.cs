#nullable enable

namespace AskalePortal.Data.Contracts.Detached;

public sealed class ConfigDto
{
    public int Id { get; set; }

    public string title { get; set; } = null!;

    public string name { get; set; } = null!;

    public string appServerHost { get; set; } = null!;

    public string systemNumber { get; set; } = null!;

    public string userName { get; set; } = null!;

    public string password { get; set; } = null!;

    public string client { get; set; } = null!;

    public string language { get; set; } = null!;

    public string poolSize { get; set; } = null!;

    public string peakConnectionsLimit { get; set; } = null!;

    public string idleTimeout { get; set; } = null!;

    public string systemId { get; set; } = null!;

    public string sapRouter { get; set; } = null!;

    public bool isDefault { get; set; }

    public bool enabled { get; set; }

    public DateTime? createdDate { get; set; }

    public int? createdUserId { get; set; }

    public DateTime? updatedDate { get; set; }

    public int? updatedUserId { get; set; }

}
