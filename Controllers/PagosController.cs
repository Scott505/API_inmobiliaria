using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNet.Models;

namespace ApiNet.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly DataContext _context;

        public PagosController(DataContext context)
        {
            _context = context;
        }

        // GET: /api/pagos/contrato/{id}
        [HttpGet("contrato/{id}")]
        public async Task<ActionResult<IEnumerable<Pago>>> GetPagosPorContrato(int id)
        {
            try
            {
                var pagos = await _context.Pagos
                    .Include(p => p.Contrato)
                    .ThenInclude(c => c.Inquilino)
                    .Where(p => p.IdContrato == id)
                    .ToListAsync();

                if (pagos == null || pagos.Count == 0)
                    return NotFound();

                return Ok(pagos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
