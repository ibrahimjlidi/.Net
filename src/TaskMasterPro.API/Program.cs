using Microsoft.EntityFrameworkCore;
using TaskMasterPro.API.Middleware;
using TaskMasterPro.Application.DependencyInjection;
using TaskMasterPro.Infrastructure.DependencyInjection;
using TaskMasterPro.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// === Services ===
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "TaskMasterPro API",
        Version = "v1",
        Description = "A project & task management REST API built with Clean Architecture, CQRS, and .NET 8"
    });
});

// Clean Architecture layers
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// === Pipeline ===
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskMasterPro API v1"));
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Auto-migrate on startup (dev friendly)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();

// Needed for integration tests
public partial class Program { }

