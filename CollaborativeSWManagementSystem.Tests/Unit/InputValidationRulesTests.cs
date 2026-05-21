using CollaborativeSWManagementSystem.Models;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    public class InputValidationRulesTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t")]
        public void HasRequiredText_WithEmptyOrWhitespaceValue_ReturnsFalse(string value)
        {
            var result = InputValidationRules.HasRequiredText(value);

            Assert.False(result);
        }

        [Theory]
        [InlineData("hello")]
        [InlineData("  hello  ")]
        public void HasRequiredText_WithNonEmptyValue_ReturnsTrue(string value)
        {
            var result = InputValidationRules.HasRequiredText(value);

            Assert.True(result);
        }

        [Fact]
        public void IsWithinMaxLength_WithOverLimitMessage_ReturnsFalse()
        {
            var message = new string('a', MessageConstraints.MaxMessageLength + 1);

            var result = InputValidationRules.IsWithinMaxLength(
                message,
                MessageConstraints.MaxMessageLength);

            Assert.False(result);
        }

        [Fact]
        public void IsWithinMaxLength_WithMaxLengthMessage_ReturnsTrue()
        {
            var message = new string('a', MessageConstraints.MaxMessageLength);

            var result = InputValidationRules.IsWithinMaxLength(
                message,
                MessageConstraints.MaxMessageLength);

            Assert.True(result);
        }

        [Fact]
        public void IsWithinMaxLength_WithOverLimitChannelName_ReturnsFalse()
        {
            var channelName = new string('c', ChannelConstraints.MaxChannelNameLength + 1);

            var result = InputValidationRules.IsWithinMaxLength(
                channelName,
                ChannelConstraints.MaxChannelNameLength);

            Assert.False(result);
        }

        [Fact]
        public void IsWithinMaxLength_WithOverLimitWorkspaceName_ReturnsFalse()
        {
            var workspaceName = new string('w', WorkspaceConstraints.MaxWorkspaceNameLength + 1);

            var result = InputValidationRules.IsWithinMaxLength(
                workspaceName,
                WorkspaceConstraints.MaxWorkspaceNameLength);

            Assert.False(result);
        }

        [Theory]
        [InlineData("general", "general")]
        [InlineData(" General ", "general")]
        [InlineData("General   Chat", "general chat")]
        [InlineData("GENERAL CHAT", "general chat")]
        public void NormalizeTextForComparison_TrimsCollapsesWhitespaceAndLowercases(
            string input,
            string expected)
        {
            var result = InputValidationRules.NormalizeTextForComparison(input);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void HasRequiredText_WithNullValue_ReturnsFalse()
        {
            var result = InputValidationRules.HasRequiredText(null);

            Assert.False(result);
        }

        [Fact]
        public void IsWithinMaxLength_WithNullValue_ReturnsTrue()
        {
            var result = InputValidationRules.IsWithinMaxLength(null, MessageConstraints.MaxMessageLength);

            Assert.True(result);
        }

        [Fact]
        public void NormalizeTextForComparison_WithNullValue_ReturnsEmptyString()
        {
            var result = InputValidationRules.NormalizeTextForComparison(null);

            Assert.Equal(string.Empty, result);
        }
    }
}