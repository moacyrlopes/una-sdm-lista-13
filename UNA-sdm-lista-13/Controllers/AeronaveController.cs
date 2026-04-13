using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AeronaveController : ControllerBase
{
    private readonly AppDbContext _context;

    public AeronaveController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Criar(Aeronave aeronave)
    {
        _context.Aeronaves.Add(aeronave);
        _context.SaveChanges();
        return Ok(aeronave);
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_context.Aeronaves.ToList());
    }
}