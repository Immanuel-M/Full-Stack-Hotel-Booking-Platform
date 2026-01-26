// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

using HotelManagementSystem.Server.DataAccess;
using HotelManagementSystem.Server.Services;

var builder = WebApplication.CreateBuilder(args);


// =========================
// ENABLE CONTROLLERS + SWAGGER
// =========================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =========================
// DATABASE CONNECTION STRING
// Comes from appsettings.json → "DefaultConnection"
// =========================
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// =========================
// DEPENDENCY INJECTION
// =========================
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();

// =========================
// CORS — Allow Vite (React) Frontend
// =========================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

// =========================
// SWAGGER (Development Only)
// =========================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();

