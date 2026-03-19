using AquaMonitor.API.Mapping;

namespace AquaMonitor.API;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowViteFrontend", policyBuilder =>
            {
                policyBuilder.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // Обов'язково, якщо авторизація використовує cookies або специфічні заголовки
            });
        });
        
        services.AddMapping();
        
        return services;
    }
}