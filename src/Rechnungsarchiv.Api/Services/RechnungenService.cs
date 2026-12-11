using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Data;
using Rechnungsarchiv.Api.Dtos;
using Rechnungsarchiv.Api.Models;

namespace Rechnungsarchiv.Api.Services;

public class RechnungenService(ArchivDbContext db)
{
    // Alle Rechnungen, optional gefiltert, z. B. nur offene oder nur von einem Kunden
    public async Task<List<RechnungAntwort>> AlleAsync(bool? bezahlt, int? kundeId)
    {
        var abfrage = db.Rechnungen.AsQueryable();
        if (bezahlt is not null) abfrage = abfrage.Where(r => r.Bezahlt == bezahlt);
        if (kundeId is not null) abfrage = abfrage.Where(r => r.KundeId == kundeId);

        return await abfrage
            .OrderByDescending(r => r.Datum)
            .Select(r => new RechnungAntwort(r.Id, r.Nummer, r.Betrag, r.Datum, r.Bezahlt, r.KundeId, r.Kunde!.Name))
            .ToListAsync();
    }

    public async Task<RechnungAntwort?> FindeAsync(int id) =>
        await db.Rechnungen
            .Where(r => r.Id == id)
            .Select(r => new RechnungAntwort(r.Id, r.Nummer, r.Betrag, r.Datum, r.Bezahlt, r.KundeId, r.Kunde!.Name))
            .FirstOrDefaultAsync();

    public async Task<RechnungAntwort> AnlegenAsync(RechnungAnlegen eingabe)
    {
        var kunde = await db.Kunden.FindAsync(eingabe.KundeId)
            ?? throw new FachlicherFehler(404, $"Kunde {eingabe.KundeId} gibt es nicht.");

        var nummer = eingabe.Nummer.Trim();
        if (await db.Rechnungen.AnyAsync(r => r.Nummer == nummer))
            throw new FachlicherFehler(409, $"Die Rechnungsnummer {nummer} ist schon vergeben.");

        var rechnung = new Rechnung
        {
            Nummer = nummer, Betrag = eingabe.Betrag, Datum = eingabe.Datum, Bezahlt = false, KundeId = kunde.Id
        };
        db.Rechnungen.Add(rechnung);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Zwei Anfragen gleichzeitig: Beide haben oben "frei" gesehen, aber der eindeutige Index
            // in der Datenbank laesst nur eine durch. Fehler 2601/2627 = "doppelter Schluessel".
            throw new FachlicherFehler(409, $"Die Rechnungsnummer {nummer} ist schon vergeben.");
        }
        return new RechnungAntwort(rechnung.Id, rechnung.Nummer, rechnung.Betrag, rechnung.Datum, rechnung.Bezahlt, kunde.Id, kunde.Name);
    }

    // Auswertung: offene Betraege pro Kunde, groesster zuerst.
    // Entspricht in SQL: SELECT ... WHERE Bezahlt = 0 GROUP BY KundeId, Name HAVING SUM(Betrag) >= @mindestens
    public async Task<List<OffenerBetragProKunde>> OffenProKundeAsync(decimal mindestens) =>
        await db.Rechnungen
            .Where(r => !r.Bezahlt)                                   // WHERE Bezahlt = 0
            .GroupBy(r => new { r.KundeId, r.Kunde!.Name })           // GROUP BY KundeId, Name
            .Where(g => g.Sum(r => r.Betrag) >= mindestens)           // HAVING SUM(Betrag) >= ...
            .OrderByDescending(g => g.Sum(r => r.Betrag))             // ORDER BY ... DESC
            .Select(g => new OffenerBetragProKunde(
                g.Key.KundeId, g.Key.Name, g.Count(), g.Sum(r => r.Betrag)))
            .ToListAsync();

    // Gibt false zurueck, wenn es die Rechnung nicht gibt
    public async Task<bool> AlsBezahltMarkierenAsync(int id)
    {
        var rechnung = await db.Rechnungen.FindAsync(id);
        if (rechnung is null) return false;
        rechnung.Bezahlt = true;       // EF merkt sich die Aenderung ...
        await db.SaveChangesAsync();   // ... und macht daraus ein UPDATE
        return true;
    }
}
