using Microsoft.EntityFrameworkCore;
using Observability.Platform.Infrastructure.Data;

namespace Observability.Platform.Api.Middleware;

/// <summary>
/// Middleware para ejecutar migraciones y inicializar datos
/// </summary>
public static class DatabaseInitializationMiddleware
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ObservabilityDbContext>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Starting database initialization");

                // Aplicar migraciones pendientes
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied successfully");

                // Seed datos de demostración
                await DataSeeder.SeedAsync(dbContext);
                logger.LogInformation("Database seeded with sample data");

                // Inicializar datos de demostración avanzados
                await DataInitializer.InitializeDatabaseAsync(unitOfWork);
                logger.LogInformation("Database initialized with advanced sample data");
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while initializing the database");
                throw;
            }
        }
    }
}
