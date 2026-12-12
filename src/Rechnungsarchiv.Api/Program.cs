using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Data;
using Rechnungsarchiv.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Datenbank anmelden (Dependency Injection, wie eine Bean in Spring).
// Die Verbindungszeichenfolge kommt aus der Konfiguration, lokal aus den User Secrets.
builder.Services.AddDbContext<ArchivDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Rechnungsarchiv")));

// Eigene Services anmelden: Scoped = ein neues Objekt pro Anfrage (passt zum DbContext)
builder.Services.AddScoped<KundenService>();
builder.Services.AddScoped<RechnungenService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                          // /openapi/v1.json
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Rechnungsarchiv")); // /swagger zum Ausprobieren
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Damit die Tests die Anwendung starten koennen (WebApplicationFactory<Program>)
public partial class Program;
