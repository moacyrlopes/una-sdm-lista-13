using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReservaController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReservaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Reserva reserva)
    {
        var voo = _context.Voos.FirstOrDefault(v => v.Id == reserva.VooId);

        if (voo == null)
            return NotFound("Voo não encontrado");

        var aeronave = _context.Aeronaves.FirstOrDefault(a => a.Id == voo.AeronaveId);

        var totalReservas = _context.Reservas.Count(r => r.VooId == reserva.VooId);

        if (totalReservas >= aeronave.CapacidadePassageiros)
            return BadRequest("Voo lotado. Não é possível realizar novas reservas.");

        if (reserva.Assento.EndsWith("A") || reserva.Assento.EndsWith("F"))
        {
            Console.WriteLine("Assento na janela reservado com sucesso! +50");
        }

        _context.Reservas.Add(reserva);
        _context.SaveChanges();

        return Ok(reserva);
    }
}