using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Endpoints;
using OnlineStore.Api.Persistence;
using OnlineStore.Api.Services;
using OnlineStore.Domain.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<INotificationService, ConsoleNotificationService>();
builder.Services.AddTransient<OrderApplicationService>();
builder.Services.AddSingleton<CustomerCatalog>();
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderApiService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapOrderEndpoints();

app.Run();
