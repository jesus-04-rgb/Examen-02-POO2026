using Scalar.AspNetCore;
using CalculadoraRpn.API.Operadores;
using CalculadoraRpn.API.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IOperador, Suma>();
builder.Services.AddScoped<IOperador, Resta>();
builder.Services.AddScoped<IOperador, Multiplicacion>();
builder.Services.AddScoped<IOperador, Division>();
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

