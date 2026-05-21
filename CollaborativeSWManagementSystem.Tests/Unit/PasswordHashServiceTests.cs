using CollaborativeSWManagementSystem.Services;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-107")]
    [Trait("Jira", "CSMS-147")]
    [Trait("Area", "AuthenticationSecurity")]
    public class PasswordHashServiceTests
    {
        private readonly PasswordHashService _passwordHashService = new();

        [Fact]
        public void HashPassword_WithValidPassword_ReturnsHashDifferentFromPlaintext()
        {
            var password = "Admin123!";

            var hash = _passwordHashService.HashPassword(password);

            Assert.False(string.IsNullOrWhiteSpace(hash));
            Assert.NotEqual(password, hash);
            Assert.StartsWith("PBKDF2-SHA256$", hash);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
        {
            var password = "Owner123!";
            var hash = _passwordHashService.HashPassword(password);

            var result = _passwordHashService.VerifyPassword(hash, password);

            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
        {
            var password = "Owner123!";
            var wrongPassword = "WrongPassword123!";
            var hash = _passwordHashService.HashPassword(password);

            var result = _passwordHashService.VerifyPassword(hash, wrongPassword);

            Assert.False(result);
        }

        [Fact]
        public void VerifyPassword_WithInvalidHash_ReturnsFalse()
        {
            var result = _passwordHashService.VerifyPassword("not-a-valid-hash", "Admin123!");

            Assert.False(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void VerifyPassword_WithMissingPassword_ReturnsFalse(string? password)
        {
            var hash = _passwordHashService.HashPassword("Admin123!");

            var result = _passwordHashService.VerifyPassword(hash, password!);

            Assert.False(result);
        }

        [Fact]
        public void HashPassword_WithEmptyPassword_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _passwordHashService.HashPassword(string.Empty));
        }
    }
}