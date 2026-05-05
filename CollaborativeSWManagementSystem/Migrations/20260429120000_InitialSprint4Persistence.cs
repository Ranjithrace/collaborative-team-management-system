using System;
using CollaborativeSWManagementSystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollaborativeSWManagementSystem.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260429120000_InitialSprint4Persistence")]
    public partial class InitialSprint4Persistence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Channels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Channels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ChannelId = table.Column<int>(type: "INTEGER", nullable: false),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false),
                    Content = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Channels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "Channels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
            table: "Channels",
            columns: new[] { "Id", "Name" },
            columnTypes: new[] { "INTEGER", "TEXT" },
            values: new object[,]
            {
                { 1, "general" },
                { 2, "sprint-4" }
            });

            migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "PasswordHash", "Role", "Username" },
            columnTypes: new[] { "INTEGER", "TEXT", "TEXT", "TEXT" },
            values: new object[,]
            {
                { 1, "PBKDF2-SHA256$100000$mZpBGX/fvpFGxXO0qPP2fA==$+A+7PEAaEFNyLI0IB9TaByZg2Ywrzk1hi48gMCTOP2E=", "Admin", "admin" },
                { 2, "PBKDF2-SHA256$100000$2ouL1siv9U6X0QMAEg2YyQ==$QBSh8yqSeJDjPJOFqnh9Z12PwMMkU9AfLbEWVtb/m1E=", "Member", "member" }
            });

            migrationBuilder.InsertData(
            table: "Messages",
            columns: new[] { "Id", "AuthorId", "ChannelId", "Content", "CreatedAt" },
            columnTypes: new[] { "INTEGER", "INTEGER", "INTEGER", "TEXT", "TEXT" },
            values: new object[,]
            {
                { 1, 1, 1, "Welcome to the CSMS workspace. Use this channel for general collaboration.", new DateTimeOffset(new DateTime(2026, 4, 29, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 2, 2, 1, "Seeded member message for local persistence testing.", new DateTimeOffset(new DateTime(2026, 4, 29, 9, 5, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 3, 1, 2, "Sprint 4 persistence baseline data is ready for development.", new DateTimeOffset(new DateTime(2026, 4, 29, 9, 10, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
            });

            migrationBuilder.CreateIndex(
                name: "IX_Channels_Name",
                table: "Channels",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_AuthorId",
                table: "Messages",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ChannelId",
                table: "Messages",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Channels");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}