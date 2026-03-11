using CleanArchDemo.Application;
using CleanArchDemo.Infrastructure;
using CleanArchDemo.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(); // Register infrastructure services (e.g., DbContext, repositories)
builder.Services.AddServices(); // Register application services (e.g., PresentaionService)
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.AddPresentationEndpoints();

app.Run();
