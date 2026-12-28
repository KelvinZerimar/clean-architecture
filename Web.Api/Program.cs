using Application.Orders;
using Infrastructure.Orders;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Web.Api.Endpoints.Orders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("InMem")); //.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ??? TODO: DEBE IR EN INFRASTRUCTURE
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Mapeo del endpoint del slice
app.MapCancelOrderEndpoint();

app.Run();