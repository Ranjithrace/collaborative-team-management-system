using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IPasswordHashService _passwordHashService;

        public AuthenticationService(
            ApplicationDbContext dbContext,
            IPasswordHashService passwordHashService)
        {
            _dbContext = dbContext;
            _passwordHashService = passwordHashService;
        }

        public AuthenticationUserRecord? Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            var userRecord = FindUserByUsername(username);

            if (userRecord is null)
            {
                return null;
            }

            var isPasswordValid = _passwordHashService.VerifyPassword(userRecord.PasswordHash, password);

            return isPasswordValid ? userRecord : null;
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
                    Id = user.Id,
                    Username = user.Username,
                    PasswordHash = user.PasswordHash,
                    Role = user.Role,
                    RequiresPasswordChange = user.RequiresPasswordChange
                })
                .FirstOrDefault();
        }
    }
}