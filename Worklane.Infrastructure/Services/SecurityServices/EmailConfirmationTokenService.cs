using System.Security.Cryptography;
using System.Text;
using Worklane.Application.Abstractions.Security;

namespace Worklane.Infrastructure.Services.SecurityService
{
    public sealed class EmailConfirmationTokenService : IEmailConfirmationTokenService
    {
        public string GenerateToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(bytes);
        }

        public string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }
}