using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Hubs;
using Shared.DTOS;
using Shared.Interfaces;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DadosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHubContext<PageHub, IPageHub> _hubContext;

    public DadosController(AppDbContext context, IHubContext<PageHub, IPageHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] RegistroDataDto dto)
    {     
        dto.Hora = DateTime.Now;

        _context.Registros.Add(dto);
        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.AtualizarPaginaInteira();

        return Ok(dto);
    }

    [HttpGet]
    public async Task<List<RegistroDataDto>> Get() => await _context.Registros.OrderByDescending(x => x.Id).ToListAsync();
}