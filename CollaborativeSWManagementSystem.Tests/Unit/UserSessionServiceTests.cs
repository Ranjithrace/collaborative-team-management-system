using CollaborativeSWManagementSystem.Models.Auth;
using CollaborativeSWManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-166")]
    [Trait("Area", "Sprint6UserSessionRegression")]
    public class UserSessionServiceTests
    {
        [Fact]
        public void SetAndGetAuthenticatedUser_RoundTripsSessionWithoutLegacyGlobalRole()
        {
            var httpContext = CreateHttpContext();
            var sessionService = new UserSessionService();

            sessionService.SetAuthenticatedUser(httpContext, new AuthenticatedUserSession
            {
                UserId = 7,
                Username = "session-user",
                RequiresPasswordChange = true
            });

            var result = sessionService.GetAuthenticatedUser(httpContext);

            Assert.NotNull(result);
            Assert.Equal(7, result!.UserId);
            Assert.Equal("session-user", result.Username);
            Assert.True(result.RequiresPasswordChange);
            Assert.DoesNotContain("Role", ((TestSession)httpContext.Session).StoredValues.Single().Value);
        }

        [Fact]
        public void IsAuthenticated_ReturnsFalseWhenNoUserIsStored()
        {
            var httpContext = CreateHttpContext();
            var sessionService = new UserSessionService();

            var result = sessionService.IsAuthenticated(httpContext);

            Assert.False(result);
        }

        [Fact]
        public void ClearAuthenticatedUser_RemovesStoredUser()
        {
            var httpContext = CreateHttpContext();
            var sessionService = new UserSessionService();

            sessionService.SetAuthenticatedUser(httpContext, new AuthenticatedUserSession
            {
                UserId = 2,
                Username = "clear-me"
            });
            sessionService.ClearAuthenticatedUser(httpContext);

            Assert.Null(sessionService.GetAuthenticatedUser(httpContext));
            Assert.False(sessionService.IsAuthenticated(httpContext));
        }

        private static DefaultHttpContext CreateHttpContext()
        {
            return new DefaultHttpContext
            {
                Session = new TestSession()
            };
        }

        private sealed class TestSession : ISession
        {
            private readonly Dictionary<string, byte[]> _values = new();

            public IEnumerable<KeyValuePair<string, string>> StoredValues => _values
                .Select(value => new KeyValuePair<string, string>(
                    value.Key,
                    global::System.Text.Encoding.UTF8.GetString(value.Value)));

            public bool IsAvailable => true;

            public string Id { get; } = Guid.NewGuid().ToString("N");

            public IEnumerable<string> Keys => _values.Keys;

            public void Clear()
            {
                _values.Clear();
            }

            public Task CommitAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task LoadAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public void Remove(string key)
            {
                _values.Remove(key);
            }

            public void Set(string key, byte[] value)
            {
                _values[key] = value;
            }

            public bool TryGetValue(string key, out byte[] value)
            {
                return _values.TryGetValue(key, out value!);
            }
        }
    }
}