using Hangfire.Dashboard;

namespace Observability.Platform.Api;

/// <summary>
/// Filtro de autorización para dashboard de Hangfire
/// </summary>
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        // En desarrollo, permitir acceso; en producción, implementar autorización
        var httpContext = context.GetHttpContext();
        return httpContext.User.Identity?.IsAuthenticated ?? true;
    }
}
