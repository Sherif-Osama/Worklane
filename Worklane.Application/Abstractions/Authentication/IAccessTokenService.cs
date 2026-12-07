using Worklane.Domain.Entities;

namespace Worklane.Application.Abstractions.Authentication
{
    public interface IAccessTokenService
    {
        string GenerateAccessToken(User user);
    }
}