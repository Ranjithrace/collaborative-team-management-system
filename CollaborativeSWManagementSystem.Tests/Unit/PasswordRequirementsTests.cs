using CollaborativeSWManagementSystem.Models;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-151")]
    [Trait("Area", "Sprint6PasswordManagementRegression")]
    public class PasswordRequirementsTests
    {
        [Theory]
        [InlineData("Strong123!")]
        [InlineData("AnotherValidPassword9#")]
        public void IsValid_WithPasswordMeetingAllRequirements_ReturnsTrue(string password)
        {
            var result = PasswordRequirements.IsValid(password);

            Assert.True(result);
            Assert.Empty(PasswordRequirements.Validate(password));
        }

        [Fact]
        public void Validate_WithBlankPassword_ReturnsRequiredOnly()
        {
            var errors = PasswordRequirements.Validate("   ");

            Assert.Single(errors);
            Assert.Contains("Password is required.", errors);
        }

        [Theory]
        [InlineData("Short1!", "Password must be at least 8 characters long.")]
        [InlineData("lowercase1!", "Password must contain at least one uppercase letter.")]
        [InlineData("UPPERCASE1!", "Password must contain at least one lowercase letter.")]
        [InlineData("NoDigits!", "Password must contain at least one number.")]
        [InlineData("NoSpecial1", "Password must contain at least one special character.")]
        public void Validate_WithOneMissingRequirement_ReturnsExpectedError(
            string password,
            string expectedError)
        {
            var errors = PasswordRequirements.Validate(password);

            Assert.Contains(expectedError, errors);
            Assert.False(PasswordRequirements.IsValid(password));
        }

        [Fact]
        public void Validate_WithOverMaximumLength_ReturnsMaximumLengthError()
        {
            var password = new string('A', PasswordRequirements.MaximumLength + 1) + "a1!";

            var errors = PasswordRequirements.Validate(password);

            Assert.Contains($"Password must be {PasswordRequirements.MaximumLength} characters or fewer.", errors);
            Assert.False(PasswordRequirements.IsValid(password));
        }

        [Fact]
        public void Describe_IncludesConfiguredLengthAndCharacterRequirements()
        {
            var description = PasswordRequirements.Describe();

            Assert.Contains(PasswordRequirements.MinimumLength.ToString(), description);
            Assert.Contains(PasswordRequirements.MaximumLength.ToString(), description);
            Assert.Contains("uppercase", description);
            Assert.Contains("lowercase", description);
            Assert.Contains("number", description);
            Assert.Contains("special", description);
        }
    }
}