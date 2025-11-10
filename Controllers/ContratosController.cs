using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNet.Models;
using Microsoft.AspNetCore.Authorization;


namespace ApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ContratosController : ControllerBase
    {
        private readonly DataContext _context;

        public ContratosController(DataContext context)
        {
            _context = context;
        }

        // GET: api/contratos/inmueble/{id}
        [HttpGet("inmueble/{id}")]
        public async Task<ActionResult<Contrato>> GetContratoPorInmueble(int id)
        {
            try
            {
                var contrato = await _context.Contratos
                    .Include(c => c.Inquilino)
                    .Include(c => c.Inmueble)
                        .ThenInclude(i => i.Duenio)
                    .FirstOrDefaultAsync(c => c.IdInmueble == id);

                if (contrato == null)
                    return NotFound();

                return Ok(contrato);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
