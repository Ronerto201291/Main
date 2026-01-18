using Microsoft.AspNetCore.Authorization;

namespace Observability.Platform.Api.Authorization;

/// <summary>
/// Políticas de autorización personalizadas
/// </summary>
public static class AuthorizationPolicies
{
    public const string AdminPolicy = "AdminPolicy";
    public const string OperatorPolicy = "OperatorPolicy";
    public const string ViewerPolicy = "ViewerPolicy";

    public static void AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(AdminPolicy, policy =>
            {
                policy.RequireRole("Admin");
            })
            .AddPolicy(OperatorPolicy, policy =>
            {
                policy.RequireRole("Admin", "Operator");
            })
            .AddPolicy(ViewerPolicy, policy =>
            {
                policy.RequireRole("Admin", "Operator", "Viewer");
            })
            .AddPolicy("CanCreateAlerts", policy =>
            {
                policy.RequireRole("Admin", "Operator");
            })
            .AddPolicy("CanAcknowledgeAlerts", policy =>
            {
                policy.RequireRole("Admin", "Operator");
            })
            .AddPolicy("CanModifyHealthChecks", policy =>
            {
                policy.RequireRole("Admin");
            });
    }
}
