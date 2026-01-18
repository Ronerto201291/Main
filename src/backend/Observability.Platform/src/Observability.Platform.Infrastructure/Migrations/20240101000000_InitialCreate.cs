using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Observability.Platform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "observability");

            migrationBuilder.CreateTable(
                name: "HealthChecks",
                schema: "observability",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Endpoint = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseTimeMs = table.Column<long>(type: "bigint", nullable: true),
                    LastCheckTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsecutiveFailures = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthChecks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                schema: "observability",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Exception = table.Column<string>(type: "nvarchar(8000)", maxLength: 8000, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContextData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TraceId = table.Column<int>(type: "int", nullable: true),
                    SpanId = table.Column<int>(type: "int", nullable: true),
                    IsProcessed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Metrics",
                schema: "observability",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Alerts",
                schema: "observability",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastTriggeredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TriggeredCount = table.Column<int>(type: "int", nullable: false),
                    Channels = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_IsActive",
                schema: "observability",
                table: "Alerts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_Name",
                schema: "observability",
                table: "Alerts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_Severity",
                schema: "observability",
                table: "Alerts",
                column: "Severity");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_Status",
                schema: "observability",
                table: "Alerts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_HealthChecks_ServiceName",
                schema: "observability",
                table: "HealthChecks",
                column: "ServiceName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HealthChecks_Status",
                schema: "observability",
                table: "HealthChecks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_HealthChecks_UpdatedAt",
                schema: "observability",
                table: "HealthChecks",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Level",
                schema: "observability",
                table: "Logs",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Source",
                schema: "observability",
                table: "Logs",
                column: "Source");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Source_Timestamp",
                schema: "observability",
                table: "Logs",
                columns: new[] { "Source", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Timestamp",
                schema: "observability",
                table: "Logs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_Metrics_Name",
                schema: "observability",
                table: "Metrics",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Metrics_Name_Timestamp",
                schema: "observability",
                table: "Metrics",
                columns: new[] { "Name", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Metrics_Source",
                schema: "observability",
                table: "Metrics",
                column: "Source");

            migrationBuilder.CreateIndex(
                name: "IX_Metrics_Timestamp",
                schema: "observability",
                table: "Metrics",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts",
                schema: "observability");

            migrationBuilder.DropTable(
                name: "HealthChecks",
                schema: "observability");

            migrationBuilder.DropTable(
                name: "Logs",
                schema: "observability");

            migrationBuilder.DropTable(
                name: "Metrics",
                schema: "observability");
        }
    }
}
