using System.Linq;
using CollaborativeSWManagementSystem.Services;
using Xunit;
using DbUser = CollaborativeSWManagementSystem.Data.Entities.User;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-151")]
    [Trait("Area", "Sprint6AuthenticationRegression")]
    public class Sprint6AuthenticationRegressionTests
    {
        [Fact]
        public void Authenticate_WithCorrectPassword_ReturnsUserRecordWithPasswordChangeFlag()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var passwordHashService = new PasswordHashService();
            var authenticationService = new AuthenticationService(dbContext, passwordHashService);

            dbContext.Users.Add(new DbUser
            {
                Username = "temporary-user",
                PasswordHash = passwordHashService.HashPassword("TempPass123!"),
                Role = "Member",
                RequiresPasswordChange = true
            });
            dbContext.SaveChanges();

            var result = authenticationService.Authenticate("temporary-user", "TempPass123!");

            Assert.NotNull(result);
            Assert.Equal("temporary-user", result!.Username);
            Assert.True(result.RequiresPasswordChange);
        }

        [Fact]
        public void Authenticate_WithWrongPassword_ReturnsNull()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var passwordHashService = new PasswordHashService();
            var authenticationService = new AuthenticationService(dbContext, passwordHashService);

            dbContext.Users.Add(new DbUser
            {
                Username = "password-user",
                PasswordHash = passwordHashService.HashPassword("Correct123!"),
                Role = "Member",
                RequiresPasswordChange = false
            });
            dbContext.SaveChanges();

            var result = authenticationService.Authenticate("password-user", "Wrong123!");

            Assert.Null(result);
        }

        [Fact]
        public void GetUserByUsername_UsesCaseInsensitiveTrimmedLookup()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var passwordHashService = new PasswordHashService();
            var authenticationService = new AuthenticationService(dbContext, passwordHashService);

            dbContext.Users.Add(new DbUser
            {
                Username = "CaseUser",
                PasswordHash = passwordHashService.HashPassword("CaseUser123!"),
                Role = "Member",
                RequiresPasswordChange = false
            });
            dbContext.SaveChanges();

            var result = authenticationService.GetUserByUsername("  caseuser  ");

            Assert.NotNull(result);
            Assert.Equal("CaseUser", result!.Username);
        }

        [Fact]
        public void StoredPassword_ForRegisteredStyleUser_IsHashAndNotPlaintext()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var passwordHashService = new PasswordHashService();
            var password = "HashOnly123!";

            dbContext.Users.Add(new DbUser
            {
                Username = "hash-check-user",
                PasswordHash = passwordHashService.HashPassword(password),
                Role = "Member",
                RequiresPasswordChange = false
            });
            dbContext.SaveChanges();

            var storedHash = dbContext.Users
                .Where(user => user.Username == "hash-check-user")
                .Select(user => user.PasswordHash)
                .Single();

            Assert.NotEqual(password, storedHash);
            Assert.StartsWith("PBKDF2-SHA256$", storedHash);
            Assert.True(passwordHashService.VerifyPassword(storedHash, password));
        }
    }
}