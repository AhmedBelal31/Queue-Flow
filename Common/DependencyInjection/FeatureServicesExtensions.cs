using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QueueFlow.Features.Appointments.Services;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Auth.Services;
using QueueFlow.Features.Dashboard.Services;
using QueueFlow.Features.Employees.Services;
using QueueFlow.Features.Holidays.Services;
using QueueFlow.Features.Notifications.Options;
using QueueFlow.Features.Notifications.Services;
using QueueFlow.Features.Providers.Services;
using QueueFlow.Features.Queues.Services;
using QueueFlow.Features.Services.Services;
using QueueFlow.Features.Tickets.Services;
using QueueFlow.Features.WorkingHours.Services;

namespace QueueFlow.Common.DependencyInjection;

internal static class FeatureServicesExtensions
{
    public static IServiceCollection AddFeatureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Auth
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        // Core Management
        services.AddScoped<IProviderService, ProviderService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IServicesService, ServicesService>();
        services.AddScoped<IWorkingHoursService, WorkingHoursService>();
        services.AddScoped<IHolidayService, HolidayService>();
        services.AddScoped<IDashboardService, DashboardService>();

        // Queues & Tickets
        services.AddScoped<IQueueService, QueueService>();
        services.AddScoped<ICustomerTicketService, CustomerTicketService>();
        services.AddScoped<IStaffTicketService, StaffTicketService>();
        services.AddHostedService<TicketExpirationService>();

        // Appointments
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddHostedService<AppointmentHoldExpirationService>();

        // Notifications
        services.Configure<FirebaseOptions>(configuration.GetSection(FirebaseOptions.SectionName));
        services.AddSingleton<IFcmPushService, FirebasePushService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
