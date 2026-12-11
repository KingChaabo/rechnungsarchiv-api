using Microsoft.AspNetCore.Mvc;
using Rechnungsarchiv.Api.Dtos;
using Rechnungsarchiv.Api.Services;

namespace Rechnungsarchiv.Api.Controllers;

[ApiController]
[Route("api/rechnungen")]
public class RechnungenController(RechnungenService rechnungen) : ControllerBase
{
    // GET /api/rechnungen?bezahlt=false&kundeId=1
    [HttpGet]
    public async Task<List<RechnungAntwort>> Alle(bool? bezahlt, int? kundeId) =>
        await rechnungen.AlleAsync(bezahlt, kundeId);

    // GET /api/rechnungen/offen-pro-kunde?mindestens=100
    [HttpGet("offen-pro-kunde")]
    public async Task<List<OffenerBetragProKunde>> OffenProKunde(decimal mindestens = 0) =>
        await rechnungen.OffenProKundeAsync(mindestens);

    // GET /api/rechnungen/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RechnungAntwort>> Eine(int id)
    {
        var rechnung = await rechnungen.FindeAsync(id);
        return rechnung is null ? NotFound() : rechnung;
    }

    // POST /api/rechnungen
    [HttpPost]
    public async Task<ActionResult<RechnungAntwort>> Anlegen(RechnungAnlegen eingabe)
    {
        try
        {
            var rechnung = await rechnungen.AnlegenAsync(eingabe);
            return CreatedAtAction(nameof(Eine), new { id = rechnung.Id }, rechnung);   // 201
        }
        catch (FachlicherFehler fehler)
        {
            return Problem(detail: fehler.Message, statusCode: fehler.StatusCode);      // 404 oder 409
        }
    }

    // POST /api/rechnungen/5/bezahlt
    [HttpPost("{id:int}/bezahlt")]
    public async Task<IActionResult> AlsBezahltMarkieren(int id) =>
        await rechnungen.AlsBezahltMarkierenAsync(id) ? NoContent() : NotFound();   // 204 oder 404
}
