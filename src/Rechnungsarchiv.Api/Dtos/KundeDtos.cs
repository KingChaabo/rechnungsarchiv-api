using System.ComponentModel.DataAnnotations;

namespace Rechnungsarchiv.Api.Dtos;

// DTOs = was ueber die Schnittstelle rein- und rausgeht ("Speisekarte").
// record = kurze, unveraenderliche Datenklasse (wie ein Java-record).

// Was der Aufrufer schickt, um einen Kunden anzulegen
public record KundeAnlegen(
    [Required, MaxLength(100)] string Name,
    [MaxLength(100)] string? Stadt);

// Was die API ueber einen Kunden zurueckgibt
public record KundeAntwort(int Id, string Name, string? Stadt);

// Auswertung: wie viel ein Kunde noch offen hat (Ergebnis von GROUP BY)
public record OffenerBetrag(int KundeId, string Name, int AnzahlOffen, decimal SummeOffen);
