using System;
using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models.Auth;

namespace CollaborativeSWManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly Dictionary<string, AuthenticationUserRecord> _users;

        public AuthenticationService()
        {
            _users = new Dictionary<string, AuthenticationUserRecord>(StringComparer.OrdinalIgnoreCase)
            {
                ["admin"] = new AuthenticationUserRecord
                {
                    Username = "admin",
                    Password = "Admin123!"
                },
                ["member"] = new AuthenticationUserRecord
                {
                    Username = "member",
                    Password = "Member123!"
                }
            };
        }

        public bool VerifyCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            var normalizedUsername = username.Trim();

            if (!_users.TryGetValue(normalizedUsername, out var userRecord))
            {
                return false;
            }

            return string.Equals(userRecord.Password, password, StringComparison.Ordinal);
        }
    }
}