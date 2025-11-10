using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNet.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IO;

namespace ApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InmueblesController : ControllerBase
    {
        private readonly DataContext _context;

        public InmueblesController(DataContext context)
        {
            _context = context;
        }

        // GET: api/inmuebles
        [HttpGet]
        public async Task<ActionResult<List<Inmueble>>> GetInmueblesDelPropietario()
        {
            try
            {
                // Obtener el ID del propietario desde el token JWT
                var idPropietarioStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(idPropietarioStr))
                    return Unauthorized("No se pudo obtener el ID del propietario desde el token.");

                int idPropietario = int.Parse(idPropietarioStr);

                // Buscar los inmuebles del propietario autenticado
                var inmuebles = await _context.Inmuebles
                    .Include(i => i.Duenio)
                    .Where(i => i.IdPropietario == idPropietario)
                    .ToListAsync();

                if (inmuebles == null || inmuebles.Count == 0)
                    return NotFound("No se encontraron inmuebles para este propietario.");

                return Ok(inmuebles);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener los inmuebles: {ex.Message}");
            }
        }

        // POST: api/inmuebles/cargar
        [HttpPost("cargar")]
        public async Task<ActionResult<Inmueble>> CargarInmueble(
            [FromForm] IFormFile imagen,
            [FromForm] string direccion,
            [FromForm] string uso,
            [FromForm] string tipo,
            [FromForm] int ambientes,
            [FromForm] double superficie,
            [FromForm] double latitud,
            [FromForm] double longitud,
            [FromForm] double valor)
        {
            try
            {
                // Obtener el ID del propietario desde el token
                var idPropietarioStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(idPropietarioStr))
                    return Unauthorized("Token inválido.");

                int idPropietario = int.Parse(idPropietarioStr);

                var propietario = await _context.Propietarios
                    .FirstOrDefaultAsync(p => p.IdPropietario == idPropietario);

                if (propietario == null)
                    return Unauthorized("Propietario no encontrado.");

                // Convertir la imagen en bytes
                byte[] imagenBytes = null;
                if (imagen != null && imagen.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await imagen.CopyToAsync(memoryStream);
                        imagenBytes = memoryStream.ToArray();
                    }
                }

                // Crear el inmueble
                var inmueble = new Inmueble
                {
                    Direccion = direccion,
                    Uso = uso,
                    Tipo = tipo,
                    Ambientes = ambientes,
                    Superficie = superficie,
                    Latitud = latitud,
                    Longitud = longitud,
                    Valor = valor,
                    Imagen = imagenBytes, // Guarda la imagen como byte[]
                    Disponible = false,
                    IdPropietario = propietario.IdPropietario
                };

                _context.Inmuebles.Add(inmueble);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Inmueble cargado correctamente",
                    inmueble.IdInmueble,
                    inmueble.Direccion
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al cargar el inmueble: {ex.Message}");
            }
        }

        // GET: api/inmuebles/GetContratoVigente
        [HttpGet("GetContratoVigente")]
        public async Task<ActionResult<List<Inmueble>>> GetInmueblesContratoVigente()
        {
            var inmuebles = await _context.Inmuebles
                .Include(i => i.Duenio)
                .Where(i => i.TieneContratoVigente)
                .ToListAsync();

            return Ok(inmuebles);
        }


        // PUT: api/inmuebles/actualizar
        [HttpPut("actualizar")]
        public async Task<ActionResult<Inmueble>> ActualizarDisponibilidad(
            [FromForm] int idInmueble,
            [FromForm] bool disponible)
        {
            try
            {
                var idPropietarioStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(idPropietarioStr))
                    return Unauthorized("Token inválido.");

                int idPropietario = int.Parse(idPropietarioStr);

                var propietario = await _context.Propietarios
                    .FirstOrDefaultAsync(p => p.IdPropietario == idPropietario);

                if (propietario == null)
                    return Unauthorized("Propietario no encontrado.");

                var inmueble = await _context.Inmuebles
                    .FirstOrDefaultAsync(i => i.IdInmueble == idInmueble && i.IdPropietario == propietario.IdPropietario);

                if (inmueble == null)
                    return NotFound("Inmueble no encontrado o no pertenece al propietario autenticado.");

                inmueble.Disponible = disponible;
                await _context.SaveChangesAsync();

                return Ok(inmueble);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar disponibilidad: {ex.Message}");
            }
        }
    }
}
