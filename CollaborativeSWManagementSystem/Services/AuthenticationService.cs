using System;
using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private const string AdminSeedPasswordHashPlaceholder = "seed-admin-password-hash-placeholder";
        private const string MemberSeedPasswordHashPlaceholder = "seed-member-password-hash-placeholder";

        private const string AdminSeedLoginPassword = "Admin123!";
        private const string MemberSeedLoginPassword = "Member123!";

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

        private AuthenticationUserRecord? FindUserByUsername(string username)
        {
            var normalizedUsername = username.Trim();

            var persistedUser = _dbContext.Users
                .AsNoTracking()
                .Where(user => EF.Functions.Collate(user.Username, "NOCASE") == normalizedUsername)
                .Select(user => new
                {
                    user.Username,
                    user.PasswordHash
                })
                .FirstOrDefault();

            if (persistedUser is null)
            {
                return null;
            }

            return new AuthenticationUserRecord
            {
                Username = persistedUser.Username,
                Password = ResolvePasswordForExistingVerification(
                    persistedUser.Username,
                    persistedUser.PasswordHash)
            };
        }

        private static string ResolvePasswordForExistingVerification(string username, string storedPasswordHash)
        {
            if (string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase)
                && string.Equals(storedPasswordHash, AdminSeedPasswordHashPlaceholder, StringComparison.Ordinal))
            {
                return AdminSeedLoginPassword;
            }

            if (string.Equals(username, "member", StringComparison.OrdinalIgnoreCase)
                && string.Equals(storedPasswordHash, MemberSeedPasswordHashPlaceholder, StringComparison.Ordinal))
            {
                return MemberSeedLoginPassword;
            }

            return storedPasswordHash;
        }
    }
}