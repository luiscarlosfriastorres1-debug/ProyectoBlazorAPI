using Microsoft.EntityFrameworkCore;
using ProyectoAmonicAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AmonicDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSQL")
    ));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapGet("/Countries", async (AmonicDbContext db) =>
{
    return await db.Countries.ToListAsync();
});

app.MapGet("/Users", async (AmonicDbContext db) =>
{
    return await db.Users.ToListAsync();
});

app.MapGet("/Offices", async (AmonicDbContext db) =>
{
    return await db.Offices.ToListAsync();
});




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
