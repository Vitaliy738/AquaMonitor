using System.Text;
using AquaMonitor.Application.Common.Interfaces.Authentication;
using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.Common.Interfaces.Services;
using AquaMonitor.Infrastructure.Authentication;
using AquaMonitor.Infrastructure.Persistence;
using AquaMonitor.Infrastructure.Persistence.Repositories;
using AquaMonitor.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AquaMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddDbContext<AquaMonitorDbContext>(options => 
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AquaMonitorDbContext).Assembly.FullName)
            ));
        
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddAuth(configuration);
        
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IApplicationDbContext, AquaMonitorDbContext>();
        return services;
    }

    private static IServiceCollection AddAuth(this IServiceCollection services, ConfigurationManager configuration)
    {
        var jwtSettings = new JwtSettings();
        
        configuration.Bind(JwtSettings.SectionName, jwtSettings);

        services.AddSingleton(Options.Create(jwtSettings));
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        
        services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => 
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                };

                // Блок для перехоплення та логування причин помилки 401
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"[AUTH FAILED] {context.Exception.Message}");
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        Console.WriteLine($"[AUTH CHALLENGE] {context.Error} - {context.ErrorDescription}");
                        return Task.CompletedTask;
                    }
                };
            });
        
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}