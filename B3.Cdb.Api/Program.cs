using B3.Cdb.Api.Services;
using B3.Cdb.Api.Services.Interfaces;
using B3.Cdb.Api.Endpoints;
using B3.Cdb.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<
    ICdbCalculator,
    CdbCalculator>();

builder.Services.AddScoped<
    ITaxCalculator,
    TaxCalculator>();

builder.Services.AddScoped<
    ICdbService,
    CdbService>();

builder.Services.AddCors(
    options =>
    {
        options.AddPolicy(
            "AllowAngular",
            policy =>
            {
                policy
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithOrigins(
                        "http://localhost:4200");
            });
    });

var app = builder.Build();

app.UseCors(
    "AllowAngular");

if (app.Environment
    .IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<
    ExceptionMiddleware>();

app.MapGet("/", () =>
{
    return Results.Ok(
        "B3 CDB API is running");
});

app.MapCdbEndpoints();

app.Run();

public partial class Program;