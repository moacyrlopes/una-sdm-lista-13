using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class VooController : ControllerBase
{
    private readonly AppDbContext _context;

    public VooController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Voo voo)
    {
        var aeronaveExiste = _context.Aeronaves.Any(a => a.Id == voo.AeronaveId);

        if (!aeronaveExiste)
            return NotFound("Aeronave não encontrada.");

        var aeronaveEmUso = _context.Voos.Any(v =>
            v.AeronaveId == voo.AeronaveId && v.Status == "Em Voo");

        if (aeronaveEmUso)
            return Conflict("Aeronave indisponível, encontra-se em trânsito.");

        _context.Voos.Add(voo);
        _context.SaveChanges();

        return Ok(voo);
    }

    [HttpPatch("{id}")]
    public IActionResult AtualizarStatus(int id, string status)
    {
        var voo = _context.Voos.Find(id);

        if (voo == null)
            return NotFound();

        if ((voo.Status == "Finalizado" || voo.Status == "Cancelado") && status == "Em Voo")
            return BadRequest("Não é possível reativar um voo finalizado/cancelado.");

        voo.Status = status;
        _context.SaveChanges();

        return Ok(voo);
    }
}