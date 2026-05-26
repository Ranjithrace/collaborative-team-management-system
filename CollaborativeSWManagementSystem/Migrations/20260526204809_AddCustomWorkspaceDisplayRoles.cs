using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollaborativeSWManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomWorkspaceDisplayRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomDisplayRoleId",
                table: "WorkspaceMemberships",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustomWorkspaceDisplayRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WorkspaceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    ColorHex = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomWorkspaceDisplayRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomWorkspaceDisplayRoles_Workspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMemberships_CustomDisplayRoleId",
                table: "WorkspaceMemberships",
                column: "CustomDisplayRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomWorkspaceDisplayRoles_WorkspaceId_Name",
                table: "CustomWorkspaceDisplayRoles",
                columns: new[] { "WorkspaceId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkspaceMemberships_CustomWorkspaceDisplayRoles_CustomDisplayRoleId",
                table: "WorkspaceMemberships",
                column: "CustomDisplayRoleId",
                principalTable: "CustomWorkspaceDisplayRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkspaceMemberships_CustomWorkspaceDisplayRoles_CustomDisplayRoleId",
                table: "WorkspaceMemberships");

            migrationBuilder.DropTable(
                name: "CustomWorkspaceDisplayRoles");

            migrationBuilder.DropIndex(
                name: "IX_WorkspaceMemberships_CustomDisplayRoleId",
                table: "WorkspaceMemberships");

            migrationBuilder.DropColumn(
                name: "CustomDisplayRoleId",
                table: "WorkspaceMemberships");
        }
    }
}
