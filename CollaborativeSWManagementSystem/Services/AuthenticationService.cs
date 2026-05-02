using System;
using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _dbContext;

        public AuthenticationService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool VerifyCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            var userRecord = FindUserByUsername(username);

            if (userRecord is null)
            {
                return false;
            }

            return string.Equals(userRecord.Password, password, StringComparison.Ordinal);
        }

        public AuthenticationUserRecord? GetUserByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            return FindUserByUsername(username);
        }

        private AuthenticationUserRecord? FindUserByUsername(string username)
        {
            var normalizedUsername = username.Trim();

            return _dbContext.Users
                .AsNoTracking()
                .Where(user => EF.Functions.Collate(user.Username, "NOCASE") == normalizedUsername)
                .Select(user => new AuthenticationUserRecord
                {
                    Username = user.Username,
                    Password = user.PasswordHash,
                    Role = user.Role
                })
                .FirstOrDefault();
        }
    }
}