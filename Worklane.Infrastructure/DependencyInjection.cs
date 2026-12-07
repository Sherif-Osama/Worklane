using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Abstractions.AuditLog;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Abstractions.Configuration;
using Worklane.Application.Abstractions.Notifications;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Realtime;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Abstractions.Storage;
using Worklane.Infrastructure.BackgroundJobs.DeleteInactiveUsers;
using Worklane.Infrastructure.BackgroundJobs.InvitationExpiration;
using Worklane.Infrastructure.BackgroundJobs.OutboxRetention;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.MessageHandlers;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages;
using Worklane.Infrastructure.BackgroundJobs.RefreshTokenCleanup;
using Worklane.Infrastructure.Communication;
using Worklane.Infrastructure.Persistence;
using Worklane.Infrastructure.Persistence.Outbox;
using Worklane.Infrastructure.Persistence.Repositories;
using Worklane.Infrastructure.Services.ActivityLog;
using Worklane.Infrastructure.Services.AuditLog;
using Worklane.Infrastructure.Services.AuthenticationServices;
using Worklane.Infrastructure.Services.Caching;
using Worklane.Infrastructure.Services.Notifications;
using Worklane.Infrastructure.Services.Realtime;
using Worklane.Infrastructure.Services.SecurityService;
using Worklane.Infrastructure.Services.SecurityServices;
using Worklane.Infrastructure.Storage;

namespace Worklane.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<WorklaneDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<WorklaneDbContext>());
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
            services.AddScoped<IAccessTokenService, AccessTokenService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<IInvitationTokenService, InvitationTokenService>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
            services.Configure<AppUrlOptions>(configuration.GetSection(AppUrlOptions.SectionName));
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<WorklaneDbContext>());
            services.AddHostedService<ExpirePendingInvitationsJob>();
            services.AddScoped<InvitationExpirationService>();
            services.AddScoped<IOutbox, Outbox>();
            services.AddHostedService<ProcessOutboxMessagesJob>();
            services.AddScoped<OutboxProcessorService>();
            services.AddHostedService<OutboxRetentionCleanupJob>();
            services.AddScoped<OutboxRetentionCleanupService>();
            services.AddScoped<IEmailConfirmationTokenService, EmailConfirmationTokenService>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IOutboxMessageHandler, PasswordResetEmailOutboxMessageHandler>();
            services.AddScoped<IOutboxMessageHandler, InvitationEmailOutboxMessageHandler>();
            services.AddScoped<IOutboxMessageHandler, EmailConfirmationOutboxMessageHandler>();
            services.AddScoped<IOutboxMessageHandler, PasswordChangedNotificationOutboxMessageHandler>();
            services.AddScoped<IOutboxMessageHandler, AccountDeletedEmailHandler>();
            services.AddScoped<IOutboxMessageHandler, AccountDeactivatedEmailHandler>();
            services.AddScoped<IOutboxMessageHandler, AccountActivatedEmailHandler>();
            services.AddScoped<InactiveUserDeletionService>();
            services.AddHostedService<DeleteInactiveUsersJob>();
            services.Configure<BootstrapOptions>(configuration.GetSection(BootstrapOptions.SectionName));
            services.AddScoped<IBootstrapSecretProvider, BootstrapSecretProvider>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IActivityLogWriter, ActivityLogWriter>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<INotificationWriter, NotificationWriter>();
            services.AddScoped<IAuditLogWriter, AuditLogWriter>();
            services.AddScoped<IPostCommitNotificationDispatcher, PostCommitNotificationDispatcher>();
            services.AddScoped<ExpiredRefreshTokenCleanupService>();
            services.AddHostedService<RefreshTokenCleanupJob>();
            services.Configure<FileStorageOptions>(configuration.GetSection(FileStorageOptions.SectionName));
            services.AddSingleton<IFileStorageOptions>(sp => sp.GetRequiredService<IOptions<FileStorageOptions>>().Value);
            services.AddScoped<IFileStorage, S3FileStorage>();

            services.AddSingleton<IAmazonS3>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<FileStorageOptions>>().Value;
                var region = RegionEndpoint.GetBySystemName(options.Region);

                // 1. Direct AccessKey & SecretKey (from .env, appsettings, or user-secrets)
                if (!string.IsNullOrWhiteSpace(options.AccessKey) && !string.IsNullOrWhiteSpace(options.SecretKey))
                {
                    return new AmazonS3Client(new BasicAWSCredentials(options.AccessKey, options.SecretKey), region);
                }

                // 2. Profile name if specified
                if (!string.IsNullOrWhiteSpace(options.ProfileName))
                {
                    var chain = new CredentialProfileStoreChain();
                    if (chain.TryGetAWSCredentials(options.ProfileName, out var credentials))
                    {
                        return new AmazonS3Client(credentials, region);
                    }
                }

                // 3. Fallback to standard AWS chain (Environment variables or EC2 IAM Role)
                return new AmazonS3Client(region);
            });

            services.AddScoped<IActivityLogRepository, ActivityLogRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<IPermissionService, PermissionService>();


            var redisConnection = configuration.GetConnectionString("Redis");

            if (!string.IsNullOrWhiteSpace(redisConnection))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = "worklane:";
                });
            }
            else
            {
                services.AddDistributedMemoryCache();
            }

            services.AddHybridCache();

            services.AddSingleton<ICacheService, HybridCacheService>();
            services.AddScoped<IPostCommitCacheInvalidationDispatcher, PostCommitCacheInvalidationDispatcher>();
            return services;
        }
    }
}
