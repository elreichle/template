using template.api.Extensions;
using template.api.Middleware;
using template.application.Extensions;
using template.infrastructure.Extensions;
using template.persist.query.Extensions;
using template.persist.repo.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Serilog;

namespace template.api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // --- SERVICE REGISTRATION (BUILDER ZONE) ---

        builder.Host.UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        builder.Services.AddHttpContextAccessor();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.Authority = builder.Configuration["Auth0:Domain"];
            options.Audience = builder.Configuration["Auth0:Audience"];
        });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("MipsAdminOnly", policy =>
                    policy.RequireRole("mips:admin"));
        });

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        builder.Services.AddApiRateLimiting();

        builder.Services
            .AddApplication(builder.Configuration["LuckyPenny:BundleKey"])
            .AddInfrastructure(builder.Configuration)
            .AddQueryPersistence(builder.Configuration)
            .AddWritePersistence(builder.Configuration);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            });
        });

        // --- LOCKING THE CONTAINER ---
        var app = builder.Build();

        // --- MIDDLEWARE PIPELINE ---

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseRateLimiter();

        // Traceability and Security
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseSerilogRequestLogging();

        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}