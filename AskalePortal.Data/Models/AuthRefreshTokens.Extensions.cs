namespace AskalePortal.Data.Models;

public partial class AuthRefreshTokens
{
    public bool IsActive(DateTime utcNow) =>
        RevokedAtUtc is null && UsedAtUtc is null && ExpiresAtUtc > utcNow;
}
