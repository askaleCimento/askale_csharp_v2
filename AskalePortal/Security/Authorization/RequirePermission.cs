using Microsoft.AspNetCore.Authorization;

namespace AskalePortal.API.Security.Authorization;

// Kullanım:
//   [RequirePermission(AppModule.SIRKETLER, Permission.DELETE)]               → ROLE_11_DELETE
//   [RequireAnyPermission(AppModule.SIRKETLER, Permission.ADD, Permission.EDIT)] → ROLE_11_ADD veya ROLE_11_EDIT
//   [RequireModule(AppModule.AYARLAR)]                                          → ROLE_12_* (herhangi biri)
//
// Aynı action/controller üzerindeki birden fazla attribute'un hepsi sağlanmalıdır (VE).
// .NET 8+ IAuthorizationRequirementData sayesinde policy adı kaydetmeye gerek yoktur.
// Yetkisiz istekte JwtBearer OnForbidden event'i 403 AUTH_FORBIDDEN döner.

/// <summary>Modülde verilen yetkilerden en az biri gerekir.</summary>
public sealed record PermissionRequirement(AppModule Module, IReadOnlyList<Permission> AnyOf)
    : IAuthorizationRequirement;

/// <summary>Modülde herhangi bir yetki gerekir (Flutter hasModule).</summary>
public sealed record ModuleRequirement(AppModule Module) : IAuthorizationRequirement;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public RequirePermissionAttribute(AppModule module, Permission permission)
    {
        Module = module;
        Permission = permission;
    }

    public AppModule Module { get; }
    public Permission Permission { get; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new PermissionRequirement(Module, new[] { Permission });
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequireAnyPermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public RequireAnyPermissionAttribute(AppModule module, params Permission[] permissions)
    {
        if (permissions.Length == 0)
            throw new ArgumentException("En az bir yetki verilmelidir.", nameof(permissions));

        Module = module;
        Permissions = permissions;
    }

    public AppModule Module { get; }
    public IReadOnlyList<Permission> Permissions { get; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new PermissionRequirement(Module, Permissions);
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequireModuleAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public RequireModuleAttribute(AppModule module) => Module = module;

    public AppModule Module { get; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new ModuleRequirement(Module);
    }
}

public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.HasAny(requirement.Module, requirement.AnyOf.ToArray()))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}

public sealed class ModuleHandler : AuthorizationHandler<ModuleRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, ModuleRequirement requirement)
    {
        if (context.User.HasModule(requirement.Module))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
