using System.Linq;
using CollaborativeSWManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-145")]
    [Trait("Area", "Sprint6WorkspaceRenameDeleteRegression")]
    public class Sprint6WorkspaceRegressionTests
    {
        [Fact]
        public void RenameWorkspace_WithValidName_TrimsAndPersistsName()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var workspaceService = new WorkspaceService(dbContext);

            var result = workspaceService.RenameWorkspace(
                IntegrationTestDatabase.DefaultWorkspaceId,
                "  Renamed Workspace  ");

            var storedName = dbContext.Workspaces
                .AsNoTracking()
                .Where(workspace => workspace.Id == IntegrationTestDatabase.DefaultWorkspaceId)
                .Select(workspace => workspace.Name)
                .Single();

            Assert.Equal("Renamed Workspace", result.Name);
            Assert.Equal("Renamed Workspace", storedName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void RenameWorkspace_WithBlankName_ThrowsWithoutChangingStoredName(string submittedName)
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var workspaceService = new WorkspaceService(dbContext);

            var exception = Assert.Throws<InvalidOperationException>(() =>
                workspaceService.RenameWorkspace(
                    IntegrationTestDatabase.DefaultWorkspaceId,
                    submittedName));

            var storedName = dbContext.Workspaces
                .AsNoTracking()
                .Where(workspace => workspace.Id == IntegrationTestDatabase.DefaultWorkspaceId)
                .Select(workspace => workspace.Name)
                .Single();

            Assert.Equal("Workspace name is required.", exception.Message);
            Assert.Equal("Default Workspace", storedName);
        }

        [Fact]
        public void DeleteWorkspace_RemovesSelectedWorkspaceButKeepsUnrelatedWorkspace()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var workspaceService = new WorkspaceService(dbContext);

            workspaceService.DeleteWorkspace(IntegrationTestDatabase.RequestableWorkspaceId);

            var workspaceIds = dbContext.Workspaces
                .AsNoTracking()
                .Select(workspace => workspace.Id)
                .ToList();

            Assert.DoesNotContain(IntegrationTestDatabase.RequestableWorkspaceId, workspaceIds);
            Assert.Contains(IntegrationTestDatabase.DefaultWorkspaceId, workspaceIds);
        }

        [Fact]
        public void DeleteWorkspace_WithMissingWorkspace_ThrowsClearError()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var workspaceService = new WorkspaceService(dbContext);

            var exception = Assert.Throws<InvalidOperationException>(() =>
                workspaceService.DeleteWorkspace(999));

            Assert.Equal("Workspace was not found.", exception.Message);
        }
    }
}