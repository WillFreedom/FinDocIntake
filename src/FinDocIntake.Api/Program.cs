using FinDocIntake.Api.Endpoints;
using FinDocIntake.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("FinDocIntake")
    ?? throw new InvalidOperationException("Connection string 'FinDocIntake' is missing.");

builder.Services.AddDbContext<FinDocIntakeDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/config-check", (IConfiguration config, IHostEnvironment env) => new
{
    env.EnvironmentName,
    HasConnectionString = !string.IsNullOrEmpty(config.GetConnectionString("FinDocIntake"))
});

app.MapAccountEndpoints();

app.Run();
