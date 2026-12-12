using System.Net;
using System.Net.Http.Json;
using Rechnungsarchiv.Api.Dtos;

namespace Rechnungsarchiv.Tests;

// Alle Tests teilen sich eine TestApp (ein SQL-Server-Container fuer alle).
// Jeder Test legt eigene Kunden und eindeutige Rechnungsnummern an, damit sie sich nicht stoeren.
public class ApiTests(TestApp app) : IClassFixture<TestApp>
{
    private readonly HttpClient _client = app.CreateClient();

    private async Task<KundeAntwort> KundeAnlegen(string name)
    {
        var antwort = await _client.PostAsJsonAsync("/api/kunden", new { name, stadt = "Saarbruecken" });
        Assert.Equal(HttpStatusCode.Created, antwort.StatusCode);
        return (await antwort.Content.ReadFromJsonAsync<KundeAntwort>())!;
    }

    private Task<HttpResponseMessage> RechnungAnlegen(string nummer, decimal betrag, int kundeId) =>
        _client.PostAsJsonAsync("/api/rechnungen", new { nummer, betrag, datum = "2026-12-01", kundeId });

    [Fact]
    public async Task Kunde_anlegen_gibt_201_und_Kunde_zurueck()
    {
        var kunde = await KundeAnlegen("Becker GmbH");

        Assert.True(kunde.Id > 0);
        Assert.Equal("Becker GmbH", kunde.Name);
    }

    [Fact]
    public async Task Kunde_ohne_Namen_gibt_400()
    {
        var antwort = await _client.PostAsJsonAsync("/api/kunden", new { stadt = "Trier" });

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
    }

    [Fact]
    public async Task Rechnung_fuer_unbekannten_Kunden_gibt_404()
    {
        var antwort = await RechnungAnlegen("T-404", 50, kundeId: 999_999);

        Assert.Equal(HttpStatusCode.NotFound, antwort.StatusCode);
    }

    [Fact]
    public async Task Negativer_Betrag_gibt_400()
    {
        var kunde = await KundeAnlegen("Minus KG");

        var antwort = await RechnungAnlegen("T-MINUS", -5, kunde.Id);

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
    }

    [Fact]
    public async Task Gleiche_Rechnungsnummer_nacheinander_gibt_409()
    {
        var kunde = await KundeAnlegen("Doppelt GmbH");
        Assert.Equal(HttpStatusCode.Created, (await RechnungAnlegen("T-DOPPELT", 100, kunde.Id)).StatusCode);

        var zweite = await RechnungAnlegen("T-DOPPELT", 100, kunde.Id);

        Assert.Equal(HttpStatusCode.Conflict, zweite.StatusCode);
    }

    [Fact]
    public async Task Gleiche_Rechnungsnummer_gleichzeitig_gibt_409_statt_500()
    {
        var kunde = await KundeAnlegen("Rennen AG");
        app.Rennen.Scharf = true;   // die "zweite Anfrage" kommt der API genau vor dem Speichern zuvor

        var antwort = await RechnungAnlegen("T-RENNEN", 100, kunde.Id);

        Assert.False(app.Rennen.Scharf);                                  // der Einschub ist wirklich passiert
        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);         // und trotzdem 409, nicht 500
    }

    [Fact]
    public async Task Auswertung_summiert_nur_offene_Rechnungen_pro_Kunde()
    {
        var kunde = await KundeAnlegen("Summen OHG");
        await RechnungAnlegen("T-SUM-1", 300, kunde.Id);
        await RechnungAnlegen("T-SUM-2", 200, kunde.Id);
        var bezahlt = await (await RechnungAnlegen("T-SUM-3", 999, kunde.Id)).Content.ReadFromJsonAsync<RechnungAntwort>();
        await _client.PostAsync($"/api/rechnungen/{bezahlt!.Id}/bezahlt", null);

        var liste = await _client.GetFromJsonAsync<List<OffenerBetragProKunde>>("/api/rechnungen/offen-pro-kunde");
        var zeile = Assert.Single(liste!, z => z.KundeId == kunde.Id);

        Assert.Equal(2, zeile.AnzahlOffen);        // die bezahlte zaehlt nicht mit
        Assert.Equal(500m, zeile.SummeOffen);      // 300 + 200
    }
}
