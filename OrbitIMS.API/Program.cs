using System;
using Microsoft.EntityFrameworkCore;
using OrbitIMS.API.Infrastructure;
using OrbitIMS.API.Modules.Patients.Interfaces;
using OrbitIMS.API.Modules.Patients.Services;


var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register PostgreSQL database context

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Register application services
builder.Services.AddScoped<IPatientService, PatientService>();

var app = builder.Build();

// Console.WriteLine(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map controller endpoints
app.MapControllers();

app.Run();
