using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Worklane.Application.Common.Behaviors;

namespace Worklane.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));

                configuration.AddOpenBehavior(typeof(PermissionAuthorizationBehavior<,>));
                configuration.AddOpenBehavior(typeof(ConfirmedEmailBehavior<,>));
                configuration.AddOpenBehavior(typeof(TeamAuthorizationBehavior<,>));
                configuration.AddOpenBehavior(typeof(ProjectAuthorizationBehavior<,>));
                configuration.AddOpenBehavior(typeof(TaskAuthorizationBehavior<,>));
                configuration.AddOpenBehavior(typeof(CachingBehavior<,>));
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            return services;
        }
    }
}