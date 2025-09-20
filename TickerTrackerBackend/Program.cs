using Scalar.AspNetCore;
using TickerTrackerBackend.Repository;
using TickerTrackerBackend.Repository.IRepositories;
using TickerTrackerBackend.Service;
using TickerTrackerBackend.Service.IServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ITickerRepository, TickerRepository>();
builder.Services.AddScoped<ITickerService, TickerService>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
