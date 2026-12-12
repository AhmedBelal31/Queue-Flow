using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Providers.Services;
using Scalar.AspNetCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.AddDbContext<QueueFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            path: "Logs/queueflow-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14);
});


builder.Services.AddScoped<IProviderService, ProviderService>();

builder.Services.AddControllers();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.Run();
