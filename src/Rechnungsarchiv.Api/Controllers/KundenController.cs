using Microsoft.AspNetCore.Mvc;
using Rechnungsarchiv.Api.Dtos;
using Rechnungsarchiv.Api.Services;

namespace Rechnungsarchiv.Api.Controllers;

// Der "Kellner": nimmt HTTP-Anfragen an und gibt sie an den Service weiter.
// Java-Gegenstueck: @RestController + @RequestMapping("/api/kunden")
[ApiController]
[Route("api/kunden")]
public class KundenController(KundenService kunden) : ControllerBase
{
    // GET /api/kunden
    [HttpGet]
    public async Task<List<KundeAntwort>> Alle() => await kunden.AlleAsync();

    // GET /api/kunden/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<KundeAntwort>> Einer(int id)
    {
        var kunde = await kunden.FindeAsync(id);
        return kunde is null ? NotFound() : kunde;     // 404 oder 200
    }

    // POST /api/kunden   (ungueltige Eingaben beantwortet [ApiController] automatisch mit 400)
    [HttpPost]
    public async Task<ActionResult<KundeAntwort>> Anlegen(KundeAnlegen eingabe)
    {
        var kunde = await kunden.AnlegenAsync(eingabe);
        return CreatedAtAction(nameof(Einer), new { id = kunde.Id }, kunde);   // 201 + Adresse
    }

    // GET /api/kunden/offene-betraege?mindestens=100
    [HttpGet("offene-betraege")]
    public async Task<List<OffenerBetrag>> OffeneBetraege(decimal mindestens = 0) =>
        await kunden.OffeneBetraegeAsync(mindestens);
}
