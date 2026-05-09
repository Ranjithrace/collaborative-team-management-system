using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollaborativeSWManagementSystem.Migrations
{
    public partial class ScopeChannelsAndMessagesToWorkspace : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                PRAGMA foreign_keys = OFF;
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Channels_Name";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Messages_AuthorId";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Messages_ChannelId";
                """);

            migrationBuilder.Sql("""
                CREATE TABLE "Channels_new" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Channels" PRIMARY KEY AUTOINCREMENT,
                    "WorkspaceId" INTEGER NOT NULL DEFAULT 1,
                    "Name" TEXT NOT NULL,
                    CONSTRAINT "FK_Channels_Workspaces_WorkspaceId"
                        FOREIGN KEY ("WorkspaceId") REFERENCES "Workspaces" ("Id") ON DELETE CASCADE
                );
                """);

            migrationBuilder.Sql("""
                INSERT INTO "Channels_new" ("Id", "WorkspaceId", "Name")
                SELECT "Id", 1, "Name"
                FROM "Channels";
                """);

            migrationBuilder.Sql("""
                CREATE TABLE "Messages_new" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Messages" PRIMARY KEY AUTOINCREMENT,
                    "WorkspaceId" INTEGER NOT NULL DEFAULT 1,
                    "ChannelId" INTEGER NOT NULL,
                    "AuthorId" INTEGER NOT NULL,
                    "Content" TEXT NOT NULL,
                    "CreatedAt" TEXT NOT NULL,
                    CONSTRAINT "FK_Messages_Workspaces_WorkspaceId"
                        FOREIGN KEY ("WorkspaceId") REFERENCES "Workspaces" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_Messages_Channels_ChannelId"
                        FOREIGN KEY ("ChannelId") REFERENCES "Channels_new" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_Messages_Users_AuthorId"
                        FOREIGN KEY ("AuthorId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
                );
                """);

            migrationBuilder.Sql("""
                INSERT INTO "Messages_new" ("Id", "WorkspaceId", "ChannelId", "AuthorId", "Content", "CreatedAt")
                SELECT "Id", 1, "ChannelId", "AuthorId", "Content", "CreatedAt"
                FROM "Messages";
                """);

            migrationBuilder.Sql("""
                DROP TABLE "Messages";
                """);

            migrationBuilder.Sql("""
                DROP TABLE "Channels";
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Channels_new" RENAME TO "Channels";
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Messages_new" RENAME TO "Messages";
                """);

            migrationBuilder.Sql("""
                PRAGMA foreign_keys = ON;
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Channels_WorkspaceId_Name"
                ON "Channels" ("WorkspaceId", "Name");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Channels_WorkspaceId"
                ON "Channels" ("WorkspaceId");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Messages_WorkspaceId_ChannelId"
                ON "Messages" ("WorkspaceId", "ChannelId");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Messages_AuthorId"
                ON "Messages" ("AuthorId");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Messages_ChannelId"
                ON "Messages" ("ChannelId");
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                PRAGMA foreign_keys = OFF;
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Channels_WorkspaceId_Name";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Channels_WorkspaceId";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Messages_WorkspaceId_ChannelId";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Messages_AuthorId";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Messages_ChannelId";
                """);

            migrationBuilder.Sql("""
                CREATE TABLE "Channels_old" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Channels" PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL
                );
                """);

            migrationBuilder.Sql("""
                INSERT INTO "Channels_old" ("Id", "Name")
                SELECT "Id", "Name"
                FROM "Channels";
                """);

            migrationBuilder.Sql("""
                CREATE TABLE "Messages_old" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Messages" PRIMARY KEY AUTOINCREMENT,
                    "ChannelId" INTEGER NOT NULL,
                    "AuthorId" INTEGER NOT NULL,
                    "Content" TEXT NOT NULL,
                    "CreatedAt" TEXT NOT NULL,
                    CONSTRAINT "FK_Messages_Channels_ChannelId"
                        FOREIGN KEY ("ChannelId") REFERENCES "Channels_old" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_Messages_Users_AuthorId"
                        FOREIGN KEY ("AuthorId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
                );
                """);

            migrationBuilder.Sql("""
                INSERT INTO "Messages_old" ("Id", "ChannelId", "AuthorId", "Content", "CreatedAt")
                SELECT "Id", "ChannelId", "AuthorId", "Content", "CreatedAt"
                FROM "Messages";
                """);

            migrationBuilder.Sql("""
                DROP TABLE "Messages";
                """);

            migrationBuilder.Sql("""
                DROP TABLE "Channels";
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Channels_old" RENAME TO "Channels";
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Messages_old" RENAME TO "Messages";
                """);

            migrationBuilder.Sql("""
                PRAGMA foreign_keys = ON;
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Channels_Name"
                ON "Channels" ("Name");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Messages_AuthorId"
                ON "Messages" ("AuthorId");
                """);

            migrationBuilder.Sql("""
                CREATE INDEX "IX_Messages_ChannelId"
                ON "Messages" ("ChannelId");
                """);
        }
    }
}