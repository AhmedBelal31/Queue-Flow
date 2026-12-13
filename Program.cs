using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Providers.Services;
using QueueFlow.Middleware;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<QueueFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<IProviderService, ProviderService>();

builder.Services.AddControllers();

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
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();