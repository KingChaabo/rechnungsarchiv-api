using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Data;
using Testcontainers.MsSql;

namespace Rechnungsarchiv.Tests;

// Startet fuer die Tests einen eigenen, frischen SQL Server in Docker (Testcontainers)
// und die komplette API im Speicher. Java-Gegenstueck: @SpringBootTest + Testcontainers.
public class TestApp : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    public string ConnectionString => _sqlServer.GetConnectionString();

    // Fuer den Test "gleichzeitige Anfragen": schiebt kurz vor dem Speichern eine doppelte Nummer ein
    public DoppelteNummerEinschieben Rennen { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Rechnungsarchiv", ConnectionString);
        builder.ConfigureTestServices(services =>
            services.ConfigureDbContext<ArchivDbContext>(o => o.AddInterceptors(Rennen)));
    }

    public async Task InitializeAsync()
    {
        await _sqlServer.StartAsync();
        Rennen.ConnectionString = ConnectionString;
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ArchivDbContext>().Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _sqlServer.DisposeAsync();
        await base.DisposeAsync();
    }
}
