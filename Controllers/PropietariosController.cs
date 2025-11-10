using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNet.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;



namespace ApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropietariosController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly IConfiguration _configuration;


        public PropietariosController(DataContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/propietarios
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PropietarioDTO>> Get()
        {
            var idPropietario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idPropietario))
                return Unauthorized();

            var propietario = await _context.Propietarios
                .FirstOrDefaultAsync(p => p.IdPropietario == int.Parse(idPropietario));

            if (propietario == null)
                return NotFound();

            // Mapeo manual al DTO
            var propietarioDto = new PropietarioDTO
            {
                IdPropietario = propietario.IdPropietario,
                Nombre = propietario.Nombre,
                Apellido = propietario.Apellido,
                Dni = propietario.Dni,
                Telefono = propietario.Telefono,
                Email = propietario.Email
            };

            return Ok(propietarioDto);
        }


        // POST: api/propietarios/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string usuario, [FromForm] string clave)
        {
            var propietario = await _context.Propietarios
                .FirstOrDefaultAsync(p => p.Email == usuario);

            if (propietario == null)
                return Unauthorized("Usuario o clave incorrectos");

            // Verificar la clave hasheada con BCrypt
            bool claveValida = BCrypt.Net.BCrypt.Verify(clave, propietario.Clave);

            if (!claveValida)
                return Unauthorized("Usuario o clave incorrectos");

            // Generar JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["TokenJWT:SecretKey"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
            new Claim(ClaimTypes.NameIdentifier, propietario.IdPropietario.ToString()),
            new Claim(ClaimTypes.Name, propietario.Nombre + " " + propietario.Apellido)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["TokenJWT:Issuer"],
                Audience = _configuration["TokenJWT:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(tokenString);
        }

        [HttpPut("editar")]
[Authorize]
public async Task<ActionResult> EditarPerfil(
    [FromForm] string? nombre,
    [FromForm] string? apellido,
    [FromForm] string? dni,
    [FromForm] string? telefono,
    [FromForm] string? email)
{
    var idPropietario = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);

    if (string.IsNullOrEmpty(idPropietario))
        return Unauthorized();

    var propietario = await _context.Propietarios
        .FirstOrDefaultAsync(p => p.IdPropietario == int.Parse(idPropietario));

    if (propietario == null)
        return NotFound("Propietario no encontrado.");

    if (!string.IsNullOrWhiteSpace(nombre)) propietario.Nombre = nombre;
    if (!string.IsNullOrWhiteSpace(apellido)) propietario.Apellido = apellido;
    if (!string.IsNullOrWhiteSpace(dni)) propietario.Dni = dni;
    if (!string.IsNullOrWhiteSpace(telefono)) propietario.Telefono = telefono;
    if (!string.IsNullOrWhiteSpace(email)) propietario.Email = email;

    await _context.SaveChangesAsync();

    return Ok("Perfil actualizado correctamente.");
}


        [HttpPut("cambiar-clave")]
        [Authorize]
        public async Task<ActionResult> CambiarClave(
            [FromForm] string claveActual,
            [FromForm] string nuevaClave)
        {
            try
            {
                var idPropietario = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(idPropietario))
                    return Unauthorized();

                var propietario = await _context.Propietarios
                    .FirstOrDefaultAsync(p => p.IdPropietario == int.Parse(idPropietario));

                if (propietario == null)
                    return NotFound("Propietario no encontrado.");

                // Verificar la clave actual
                bool claveValida = BCrypt.Net.BCrypt.Verify(claveActual, propietario.Clave);

                if (!claveValida)
                    return BadRequest("La clave actual es incorrecta.");

                // Hashear y guardar la nueva clave
                propietario.Clave = BCrypt.Net.BCrypt.HashPassword(nuevaClave);
                await _context.SaveChangesAsync();

                return Ok("Clave actualizada correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al cambiar la clave: {ex.Message}");
            }
        }


    }
}
