using CalculadoraRpn.API.Operadores;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
using CalculadoraRpn.API.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IOperador, Suma>();
builder.Services.AddScoped<IOperador, Resta>();
builder.Services.AddScoped<IOperador, Multiplicacion>();
builder.Services.AddScoped<IOperador, Potencia>();

builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));
builder.Services.AddScoped<IOperador, Potencia>();

builder.Services.AddScoped<IRpnService, RpnService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.Run();

