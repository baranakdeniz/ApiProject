using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using ApiProject.WebApi.ValidationRules;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// 1. ADIM: CORS Servisini Container'a Ekleme (app = builder.Build()'den ÖNCE)
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed((host) => true)
               .AllowCredentials();
    });
}); // <--- YENÝ EKLEDÝK

builder.Services.AddScoped<IValidator<Product>, ProductValidator>();

// Add services to the container.
builder.Services.AddDbContext<ApiContext>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. ADIM: CORS Politikasýný Middleware Pipeline'a Dahil Etme
app.UseCors("CorsPolicy"); // <--- YENÝ EKLEDÝK (Routing ve Authorization civarýnda olmasý en saðlýklýsýdýr)

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();