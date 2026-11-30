using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SportsClubBookingAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Configurar SQLite con Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<SportsClubBookingAPI.Services.IBookingService, SportsClubBookingAPI.Services.BookingService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Interfaz visual en /scalar/v1
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();