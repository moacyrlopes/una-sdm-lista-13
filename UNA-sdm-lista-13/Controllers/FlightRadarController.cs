using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/radar")]
public class FlightRadarController : ControllerBase
{
    private readonly AppDbContext _context;

    public FlightRadarController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("proximos-destinos")]
    public IActionResult GetDestinos()
    {
        Thread.Sleep(2000);

        var dados = _context.Voos
            .Where(v => v.Status == "Em Voo")
            .GroupBy(v => v.Destino)
            .Select(g => new
            {
                Destino = g.Key,
                Quantidade = g.Count()
            });

        return Ok(dados);
    }
}