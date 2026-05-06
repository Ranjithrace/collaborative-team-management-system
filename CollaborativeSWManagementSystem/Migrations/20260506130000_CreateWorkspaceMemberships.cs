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

            migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "PasswordHash", "Role", "Username" },
            columnTypes: new[] { "INTEGER", "TEXT", "TEXT", "TEXT" },
            values: new object[,]
            {
                { 3, "PBKDF2-SHA256$100000$9o/xF8q8hKULT1ARDI7zJQ==$rnIU59+CNdQu8z6ZGlXnZeDj7V1omoPpepsTiNQQEpg=", "Member", "workspace-admin" },
                { 4, "PBKDF2-SHA256$100000$z0/YSH4OsWmRMtDTHDqBVw==$NMpNq/4ukAtPbSqaNQ9d3FsCP7lkMtK+Zh0ObtRiY2o=", "Member", "coder" }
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
                { 2, "Admin", 3, 1 },
                { 3, "Coder", 4, 1 },
                { 4, "Member", 2, 1 }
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
        }
    }
}