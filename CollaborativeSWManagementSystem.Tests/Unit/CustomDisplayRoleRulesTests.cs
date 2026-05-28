using CollaborativeSWManagementSystem.Models;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-160")]
    [Trait("Area", "Sprint6CustomDisplayRoleRegression")]
    public class CustomDisplayRoleRulesTests
    {
        [Theory]
        [InlineData("Owner")]
        [InlineData(" owner ")]
        [InlineData("ADMIN")]
        [InlineData("member")]
        [InlineData("Coder")]
        public void IsProtectedBuiltInRoleName_WithBuiltInRoleName_ReturnsTrue(string roleName)
        {
            var result = CustomDisplayRoleRules.IsProtectedBuiltInRoleName(roleName);

            Assert.True(result);
        }

        [Theory]
        [InlineData("Designer")]
        [InlineData("QA Lead")]
        [InlineData("")]
        public void IsProtectedBuiltInRoleName_WithCustomOrEmptyName_ReturnsFalse(string roleName)
        {
            var result = CustomDisplayRoleRules.IsProtectedBuiltInRoleName(roleName);

            Assert.False(result);
        }

        [Theory]
        [InlineData("#123ABC")]
        [InlineData("#ffffff")]
        [InlineData("#000000")]
        public void IsValidColorHex_WithValidHexColor_ReturnsTrue(string colorHex)
        {
            var result = CustomDisplayRoleRules.IsValidColorHex(colorHex);

            Assert.True(result);
        }

        [Theory]
        [InlineData("123ABC")]
        [InlineData("#123AB")]
        [InlineData("#123ABCD")]
        [InlineData("#GGGGGG")]
        [InlineData("")]
        public void IsValidColorHex_WithInvalidHexColor_ReturnsFalse(string colorHex)
        {
            var result = CustomDisplayRoleRules.IsValidColorHex(colorHex);

            Assert.False(result);
        }

        [Theory]
        [InlineData(" #abcdef ", "#ABCDEF")]
        [InlineData("not-a-color", "#2563EB")]
        [InlineData("", "#2563EB")]
        public void NormalizeColorHex_ReturnsUppercaseValidColorOrDefault(
            string colorHex,
            string expected)
        {
            var result = CustomDisplayRoleRules.NormalizeColorHex(colorHex);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("#FFFFFF", "#111827")]
        [InlineData("#000000", "#FFFFFF")]
        public void GetReadableTextColor_ReturnsContrastingTextColor(
            string backgroundColor,
            string expectedTextColor)
        {
            var result = CustomDisplayRoleRules.GetReadableTextColor(backgroundColor);

            Assert.Equal(expectedTextColor, result);
        }
    }
}