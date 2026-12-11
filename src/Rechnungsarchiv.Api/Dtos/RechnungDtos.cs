using System.ComponentModel.DataAnnotations;

namespace Rechnungsarchiv.Api.Dtos;

// Was der Aufrufer schickt, um eine Rechnung anzulegen
public record RechnungAnlegen(
    [Required, MaxLength(30)] string Nummer,
    [Range(0.01, 1_000_000)] decimal Betrag,   // kein negativer Betrag (wie @Min in OrderLab)
    DateOnly Datum,
    int KundeId);

// Was die API ueber eine Rechnung zurueckgibt
public record RechnungAntwort(
    int Id, string Nummer, decimal Betrag, DateOnly Datum, bool Bezahlt, int KundeId, string KundeName);

// Auswertung: wie viel ein Kunde noch offen hat
public record OffenerBetragProKunde(int KundeId, string KundeName, int AnzahlOffen, decimal SummeOffen);
