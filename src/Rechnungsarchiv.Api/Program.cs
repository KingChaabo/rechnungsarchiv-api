using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Datenbank anmelden (Dependency Injection, wie eine Bean in Spring).
// Die Verbindungszeichenfolge kommt aus der Konfiguration, lokal aus den User Secrets.
builder.Services.AddDbContext<ArchivDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Rechnungsarchiv")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
