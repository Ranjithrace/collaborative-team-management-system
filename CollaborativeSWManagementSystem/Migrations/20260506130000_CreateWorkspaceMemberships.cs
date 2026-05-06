using CollaborativeSWManagementSystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollaborativeSWManagementSystem.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260506130000_CreateWorkspaceMemberships")]
    public partial class CreateWorkspaceMemberships : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workspaces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workspaces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkspaceMemberships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    WorkspaceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkspaceMemberships", x => x.Id);

                    table.ForeignKey(
                        name: "FK_WorkspaceMemberships_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_WorkspaceMemberships_Workspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                """
                UPDATE "Users"
                SET "PasswordHash" = 'PBKDF2-SHA256$100000$xsdovIvIJQ2S6jSwO9EYgQ==$dPsSf1p9Few6kfpvCQmCQgeE36LSxpbfwL0qJ5nfYSY=',
                    "Role" = 'Admin',
                    "Username" = 'admin'
                WHERE "Id" = 1;
                """);

            migrationBuilder.Sql(
                """
                UPDATE "Users"
                SET "PasswordHash" = 'PBKDF2-SHA256$100000$Wl2VA8oBQqRT9BABr2A8dg==$JSPqELlHaZVAPT8NGaK+TvaOXRT0lMPObwausZrefdo=',
                    "Role" = 'Member',
                    "Username" = 'member'
                WHERE "Id" = 2;
                """);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Role", "Username" },
                columnTypes: new[] { "INTEGER", "TEXT", "TEXT", "TEXT" },
                values: new object[,]
                {
                    { 3, "PBKDF2-SHA256$100000$84R8/PrpMXtmFixsyVgvDQ==$DKcqPtcVy8Fot+Bo2EWtKkiYU+EmDp/NesstfUjETzc=", "Owner", "workspace-owner" },
                    { 4, "PBKDF2-SHA256$100000$VfCr9t/8Ge8enN/lDclAfQ==$PuIOrtZzEq6IDS93K4nzqAmkY+pX8vi8ZrlA2Da7CMA=", "Admin", "workspace-admin" },
                    { 5, "PBKDF2-SHA256$100000$MPiqNuwx8Nwh3k+joVct/g==$pF2jaQxWika2UZgG4cxUzRBQzrP57zTToSCYFf163Gc=", "Coder", "workspace-coder" },
                    { 6, "PBKDF2-SHA256$100000$d+CkSp3PMsyiiOUF2efYIQ==$H+bUvoKR/y+HjaJdrjeFO9lY6qT8g3Lbt/l+JjodVWM=", "Member", "workspace-member" },
                    { 7, "PBKDF2-SHA256$100000$u3tw49zBjdsdscF/CzRfSQ==$Nd/qN04gM4U9MVv6WXRPXZpBnlxN5FNRQxRwzvQSc/M=", "Admin", "admin-demo" }
                });

            migrationBuilder.InsertData(
                table: "Workspaces",
                columns: new[] { "Id", "Name" },
                columnTypes: new[] { "INTEGER", "TEXT" },
                values: new object[] { 1, "Default Workspace" });

            migrationBuilder.InsertData(
                table: "WorkspaceMemberships",
                columns: new[] { "Id", "Role", "UserId", "WorkspaceId" },
                columnTypes: new[] { "INTEGER", "TEXT", "INTEGER", "INTEGER" },
                values: new object[,]
                {
                    { 1, "Owner", 1, 1 },
                    { 2, "Member", 2, 1 },
                    { 3, "Owner", 3, 1 },
                    { 4, "Admin", 4, 1 },
                    { 5, "Coder", 5, 1 },
                    { 6, "Member", 6, 1 },
                    { 7, "Admin", 7, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMemberships_UserId_WorkspaceId",
                table: "WorkspaceMemberships",
                columns: new[] { "UserId", "WorkspaceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMemberships_WorkspaceId",
                table: "WorkspaceMemberships",
                column: "WorkspaceId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkspaceMemberships");

            migrationBuilder.DropTable(
                name: "Workspaces");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.Sql(
                """
                UPDATE "Users"
                SET "PasswordHash" = 'PBKDF2-SHA256$100000$mZpBGX/fvpFGxXO0qPP2fA==$+A+7PEAaEFNyLI0IB9TaByZg2Ywrzk1hi48gMCTOP2E=',
                    "Role" = 'Admin',
                    "Username" = 'admin'
                WHERE "Id" = 1;
                """);

            migrationBuilder.Sql(
                """
                UPDATE "Users"
                SET "PasswordHash" = 'PBKDF2-SHA256$100000$2ouL1siv9U6X0QMAEg2YyQ==$QBSh8yqSeJDjPJOFqnh9Z12PwMMkU9AfLbEWVtb/m1E=',
                    "Role" = 'Member',
                    "Username" = 'member'
                WHERE "Id" = 2;
                """);
        }
    }
}