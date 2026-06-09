using MentalHealth_.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth_.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProntuarioController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProntuarioController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Prontuario
    [HttpGet]
    public async Task<IActionResult> ListarPacientes()
    {
        var pacientes = await _context.Usuarios
            .Select(u => new {
                u.Id,
                u.Nome,
                u.Email,
                u.FotoPerfil
            })
            .ToListAsync();

        return Ok(pacientes);
    }

    // GET: api/Prontuario/1
    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarProntuario(int id)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario == null)
            return NotFound(new { mensagem = "Paciente não encontrado." });

        var avaliacoes = await _context.Avaliacoes
            .Where(a => a.UsuarioId == id)
            .OrderByDescending(a => a.Data)
            .Take(7)
            .ToListAsync();

        var pesquisas = await _context.Pesquisas
            .Where(p => p.UsuarioId == id)
            .OrderByDescending(p => p.Data)
            .Take(30)
            .ToListAsync();

        return Ok(new
        {
            paciente = new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.FotoPerfil
            },
            avaliacoes,
            pesquisas
        });
    }
}