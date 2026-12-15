using System.Text;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using QueueFlow.Common.Exceptions;
using QueueFlow.Common.Filters;
using QueueFlow.Features.Appointments.Services;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Auth.Options;
using QueueFlow.Features.Auth.Services;
using QueueFlow.Features.Dashboard.Services;
using QueueFlow.Features.Employees.Services;
using QueueFlow.Features.Holidays.Services;
using QueueFlow.Features.Notifications.Options;
using QueueFlow.Features.Notifications.Services;
using QueueFlow.Features.Providers.Services;
using QueueFlow.Features.Providers.Validators;
using QueueFlow.Features.Queues.Services;
using QueueFlow.Features.Services.Services;
using QueueFlow.Features.Tickets.Services;
using QueueFlow.Features.WorkingHours.Services;

namespace QueueFlow.Common.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<FirebaseOptions>(configuration.GetSection(FirebaseOptions.SectionName));

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? new JwtOptions();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/queue"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();
        services.AddSignalR();

        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.SetIsOriginAllowed(_ => true)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services.AddValidatorsFromAssemblyContaining<CreateProviderRequestValidator>();

        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "QueueFlow API";
                document.Info.Version = "v1";
                document.Info.Description =
                    "REST API for QueueFlow — managing service providers, services, employees, customers, and appointments.";

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter your JWT token."
                };

                document.Security ??= [];
                document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });

                return Task.CompletedTask;
            });
        });

        services.AddProblemDetails();

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IProviderService, ProviderService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IServicesService, ServicesService>();
        services.AddScoped<IWorkingHoursService, WorkingHoursService>();
        services.AddScoped<IHolidayService, HolidayService>();
        services.AddScoped<IQueueService, QueueService>();
        services.AddScoped<ICustomerTicketService, CustomerTicketService>();
        services.AddScoped<IStaffTicketService, StaffTicketService>();
        services.AddHostedService<TicketExpirationService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddHostedService<AppointmentHoldExpirationService>();
        services.AddSingleton<IFcmPushService, FirebasePushService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddScoped<ValidationFilter>();

        services.AddControllers(options =>
        {
            options.Filters.AddService<ValidationFilter>();
            options.Filters.Add<ApiResponseFilter>();
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key.TrimStart('$', '.'),
                        kvp => kvp.Value!.Errors.Select(e =>
                        {
                            if (e.ErrorMessage.Contains("System.TimeOnly", StringComparison.OrdinalIgnoreCase))
                                return "Invalid time format. Use HH:mm or HH:mm:ss (e.g. 09:00:00).";

                            if (e.ErrorMessage.Contains("System.DateOnly", StringComparison.OrdinalIgnoreCase))
                                return "Invalid date format. Use yyyy-MM-dd (e.g. 2026-05-01).";

                            if (e.ErrorMessage.Contains("could not be converted", StringComparison.OrdinalIgnoreCase))
                                return "Invalid value format.";

                            return e.ErrorMessage;
                        }).ToArray());

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = "One or more validation errors occurred.",
                    Instance = context.HttpContext.Request.Path
                };

                problemDetails.Extensions["errorCode"] = "VALIDATION_ERROR";
                problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                problemDetails.Extensions["errors"] = errors;

                return new BadRequestObjectResult(problemDetails)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };
        });

        
        
        return services;
    }
}