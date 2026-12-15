using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Data;
using QueueFlow.Common.DependencyInjection;
using QueueFlow.Data;
using QueueFlow.Features.Notifications.Hubs;
using QueueFlow.Middleware;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddDbContext<QueueFlowDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

Serilog.Debugging.SelfLog.Enable(Console.Error);

builder.Host.UseSerilog((context, configuration) =>
{
    var logPath = Path.Combine(
        context.HostingEnvironment.ContentRootPath,
        "Logs",
        "queueflow-.log"
    );

    // configuration
    //     .MinimumLevel.Information()
    //     .WriteTo.Console()
    //     .WriteTo.File(
    //         path: logPath,
    //         rollingInterval: RollingInterval.Day
    //     );
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            path: logPath,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14);
});

var app = builder.Build();


app.UseMiddleware<CorrelationIdMiddleware>();

app.UseExceptionHandler();

app.UseSerilogRequestLogging();

// app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    await DbSeeder.SeedAsync(app.Services);
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("QueueFlow API");
    });
}

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
app.MapHub<QueueHub>("/hubs/queue");

app.Run();