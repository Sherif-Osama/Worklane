using Microsoft.Extensions.Options;
using Worklane.Application.Abstractions.Configuration;

namespace Worklane.Infrastructure.Services.AuthenticationServices
{
    public sealed class BootstrapSecretProvider(IOptions<BootstrapOptions> options) : IBootstrapSecretProvider
    {
        public string? AdminSecret => options.Value.AdminSecret;
    }
}