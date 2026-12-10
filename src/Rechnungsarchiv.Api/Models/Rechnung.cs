namespace Rechnungsarchiv.Api.Models;

// Eine Rechnung im Archiv. Gehoert genau zu einem Kunden.
public class Rechnung
{
    public int Id { get; set; }
    public required string Nummer { get; set; }       // z. B. "RE-2026-001", eindeutig
    public decimal Betrag { get; set; }               // decimal statt double: genau bei Geldbetraegen
    public DateOnly Datum { get; set; }               // nur Datum, ohne Uhrzeit
    public bool Bezahlt { get; set; }                 // wird in SQL Server zu BIT

    public int KundeId { get; set; }                  // Fremdschluessel auf Kunde.Id
    public Kunde? Kunde { get; set; }                 // Navigation zum Kunden
}
