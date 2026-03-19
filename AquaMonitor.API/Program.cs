using AquaMonitor.API;
using AquaMonitor.API.Middlewares;
using AquaMonitor.Application;
using AquaMonitor.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services
        .AddPresentation()
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    builder.Services.AddControllers();
}

var app = builder.Build();
{
    app.UseExceptionHandler("/error");
    app.Map("/error", (HttpContext context) =>
    {
        Exception? exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        return Results.Problem();
    } );

    app.UseHttpsRedirection();
    
    app.UseCors("AllowViteFrontend");
    
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<SubjectContextMiddleware>();
    
    app.MapControllers();
    
    app.Run();
}