namespace Rechnungsarchiv.Api.Models;

// Ein Kunde, dem Rechnungen gestellt werden.
// Java-Gegenstueck: eine @Entity-Klasse in Spring Data JPA.
public class Kunde
{
    public int Id { get; set; }                       // Primaerschluessel, zaehlt automatisch hoch (IDENTITY)
    public required string Name { get; set; }         // required = muss beim Erstellen gesetzt werden
    public string? Stadt { get; set; }                // string? = darf leer (NULL) sein

    // Navigation: alle Rechnungen dieses Kunden (eine Seite der 1:n-Beziehung)
    public List<Rechnung> Rechnungen { get; set; } = new();
}
