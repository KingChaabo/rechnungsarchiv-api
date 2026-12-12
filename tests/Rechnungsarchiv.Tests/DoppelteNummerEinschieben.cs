using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Rechnungsarchiv.Api.Models;

namespace Rechnungsarchiv.Tests;

// Simuliert eine zweite, gleichzeitige Anfrage: Wenn scharf geschaltet, speichert er direkt
// vor dem INSERT der API eine Rechnung mit derselben Nummer ueber eine eigene Verbindung.
// So ist die Pruefung im Service schon vorbei, und nur der eindeutige Index kann noch helfen.
public class DoppelteNummerEinschieben : SaveChangesInterceptor
{
    public string ConnectionString { get; set; } = "";
    public bool Scharf { get; set; }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var neu = eventData.Context?.ChangeTracker.Entries<Rechnung>()
            .FirstOrDefault(e => e.State == EntityState.Added)?.Entity;

        if (Scharf && neu is not null)
        {
            Scharf = false;
            await using var verbindung = new SqlConnection(ConnectionString);
            await verbindung.OpenAsync(cancellationToken);
            await using var befehl = verbindung.CreateCommand();
            befehl.CommandText = "INSERT INTO Rechnungen (Nummer, Betrag, Datum, Bezahlt, KundeId) VALUES (@n, 1, '2026-01-01', 0, @k)";
            befehl.Parameters.AddWithValue("@n", neu.Nummer);
            befehl.Parameters.AddWithValue("@k", neu.KundeId);
            await befehl.ExecuteNonQueryAsync(cancellationToken);
        }
        return result;
    }
}
