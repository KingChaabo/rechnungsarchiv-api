namespace Rechnungsarchiv.Api.Services;

// Fehler aus der Geschaeftslogik, z. B. "Kunde gibt es nicht" (404) oder "Nummer schon vergeben" (409).
// Wie die DomainException in OrderLab.
public class FachlicherFehler(int statusCode, string meldung) : Exception(meldung)
{
    public int StatusCode { get; } = statusCode;
}
