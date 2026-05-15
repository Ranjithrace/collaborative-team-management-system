using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollaborativeSWManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedRequestableWorkspaceForAccessRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
            INSERT INTO "Workspaces" ("Name")
            SELECT 'Game Dev Workspace'
            WHERE NOT EXISTS (
                SELECT 1
                FROM "Workspaces"
                WHERE "Name" = 'Game Dev Workspace'
            );
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
            DELETE FROM "Workspaces"
            WHERE "Name" = 'Game Dev Workspace';
            """);
        }
    }
}
