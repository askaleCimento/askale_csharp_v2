using System.Security.Claims;

namespace AskalePortal.API.Security.Authorization;

/// <summary>
/// RoleDetail kolonlarının (canSee, canAdd, ...) karşılığı.
/// Claim formatı AuthService.BuildRolesAsync ile aynıdır: ROLE_{moduleId}_{PERMISSION}.
/// </summary>
public enum Permission
{
    SEE,
    ADD,
    EDIT,
    DELETE,
    APPROVE,
    SEE_LOGS,
}

/// <summary>
/// Flutter tarafındaki lib/core/access/app_access.dart dosyasının C# karşılığı.
/// Aynı claim'leri okur ve aynı kuralları uygular. Flutter yalnızca butonu
/// gizler; asıl kontrol burada yapılır.
/// </summary>
public static class AppAccess
{
    // Flutter AppAccess.has(): bu yetkilerden biri varsa her şeye izin verir.
    private static readonly string[] SuperAuthorities = { "ROLE_ADMIN", "ROLE_SUPER_ADMIN", "*" };

    /// <summary>ROLE_74_SEE gibi claim adını üretir.</summary>
    public static string Authority(AppModule module, Permission permission)
        => $"ROLE_{(int)module}_{permission}";

    /// <summary>Flutter: AppAccess.has('ROLE_${MODULES.X.value}_EDIT')</summary>
    public static bool Has(this ClaimsPrincipal user, AppModule module, Permission permission)
        => user.IsInRole(Authority(module, permission)) || IsSuperUser(user);

    /// <summary>Verilen yetkilerden en az biri varsa true (VEYA).</summary>
    public static bool HasAny(this ClaimsPrincipal user, AppModule module, params Permission[] permissions)
        => permissions.Any(p => user.Has(module, p));

    /// <summary>
    /// Flutter: AppAccess.hasModule(MODULES.X.value).
    /// Modülde herhangi bir yetkisi (SEE/ADD/EDIT/...) varsa true.
    /// </summary>
    public static bool HasModule(this ClaimsPrincipal user, AppModule module)
    {
        if (IsSuperUser(user)) return true;

        string exact = $"ROLE_{(int)module}";
        string prefix = exact + "_";
        return user.FindAll(ClaimTypes.Role)
            .Any(c => c.Value == exact || c.Value.StartsWith(prefix, StringComparison.Ordinal));
    }

    /// <summary>
    /// İşlemi yapan kullanıcının id'si. İstemciden gelen userId yerine her zaman bu kullanılmalıdır.
    /// </summary>
    public static int GetUserId(this ClaimsPrincipal user)
        => TryGetUserId(user, out int id)
            ? id
            : throw new UnauthorizedAccessException("Token içinde geçerli userId bulunamadı.");

    public static bool TryGetUserId(this ClaimsPrincipal user, out int userId)
        => int.TryParse(user.FindFirstValue("userId"), out userId) && userId > 0;

    private static bool IsSuperUser(ClaimsPrincipal user)
        => SuperAuthorities.Any(user.IsInRole);
}
