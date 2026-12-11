using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Data;
using Rechnungsarchiv.Api.Dtos;
using Rechnungsarchiv.Api.Models;

namespace Rechnungsarchiv.Api.Services;

// Der "Koch": Geschaeftslogik fuer Kunden. Bekommt den DbContext per Konstruktor (Dependency Injection).
public class KundenService(ArchivDbContext db)
{
    public async Task<List<KundeAntwort>> AlleAsync() =>
        await db.Kunden
            .OrderBy(k => k.Name)
            .Select(k => new KundeAntwort(k.Id, k.Name, k.Stadt))   // gleich ins DTO umwandeln
            .ToListAsync();

    public async Task<KundeAntwort?> FindeAsync(int id) =>
        await db.Kunden
            .Where(k => k.Id == id)
            .Select(k => new KundeAntwort(k.Id, k.Name, k.Stadt))
            .FirstOrDefaultAsync();                                   // null, wenn es ihn nicht gibt

    public async Task<KundeAntwort> AnlegenAsync(KundeAnlegen eingabe)
    {
        var kunde = new Kunde { Name = eingabe.Name.Trim(), Stadt = eingabe.Stadt?.Trim() };
        db.Kunden.Add(kunde);          // vormerken
        await db.SaveChangesAsync();   // jetzt wirklich INSERT in die Datenbank
        return new KundeAntwort(kunde.Id, kunde.Name, kunde.Stadt);
    }
}
