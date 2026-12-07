namespace Worklane.Application.Features.Authentication.Commands.Login
{
    public sealed record LoginResponse(string AccessToken, string RefreshToken);
}