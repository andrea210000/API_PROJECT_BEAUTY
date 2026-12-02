using API_PROJECT_BEAUTY.DTOs;
using API_PROJECT_BEAUTY.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API_PROJECT_BEAUTY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResenaController : ControllerBase
    {
        private readonly ProjectBeautyContext _context;
        public ResenaController(ProjectBeautyContext context) { _context = context; }

        private async Task<Usuario?> ObtenerUsuarioLogueado()
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(claimId) || !int.TryParse(claimId, out int idUsuario)) return null;
            return await _context.Usuarios.Include(u => u.IdClienteNavigation).FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        private static string NombreCliente(Usuario u)
        {
            var c = u.IdClienteNavigation;
            if (c == null) return u.Nombre;
            var nombre = $"{c.Nombres} {c.Apellidos}".Trim();
            return string.IsNullOrWhiteSpace(nombre) ? u.Nombre : nombre;
        }

        private static string Iniciales(string nombre)
        {
            var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 0) return "BS";
            if (partes.Length == 1) return partes[0].Substring(0, Math.Min(2, partes[0].Length)).ToUpper();
            return (partes[0][0].ToString() + partes[1][0].ToString()).ToUpper();
        }

        private static ResenaResponseDto Map(Resena r)
        {
            var nombre = NombreCliente(r.IdUsuarioNavigation);
            return new ResenaResponseDto
            {
                IdResena = r.IdResena,
                Calificacion = r.Calificacion,
                Comentario = r.Comentario,
                Fecha = r.Fecha,
                NombreCliente = nombre,
                Iniciales = Iniciales(nombre),
                IdServicio = r.IdServicio,
                ServicioNombre = r.IdServicioNavigation?.Nombre,
                IdProducto = r.IdProducto,
                ProductoNombre = r.IdProductoNavigation?.Nombre
            };
        }

        [HttpGet("Recientes")]
        public async Task<ActionResult<List<ResenaResponseDto>>> Recientes([FromQuery] int take = 6)
        {
            take = Math.Clamp(take, 1, 20);
            var data = await _context.Resenas.Where(r => r.Estado == "VISIBLE")
                .Include(r => r.IdUsuarioNavigation).ThenInclude(u => u.IdClienteNavigation)
                .Include(r => r.IdServicioNavigation).Include(r => r.IdProductoNavigation)
                .OrderByDescending(r => r.Fecha).Take(take).ToListAsync();
            return Ok(data.Select(Map).ToList());
        }

        [HttpGet("Resumen")]
        public async Task<ActionResult<ResumenResenasDto>> Resumen()
        {
            var visibles = await _context.Resenas.Where(r => r.Estado == "VISIBLE").ToListAsync();
            var total = visibles.Count;
            var promedio = total == 0 ? 0 : Math.Round(visibles.Average(r => r.Calificacion), 1);
            var servicios = visibles.Where(r => r.IdServicio != null).GroupBy(r => r.IdServicio!.Value)
                .Select(g => new ResumenItemResenaDto { Id = g.Key, Promedio = Math.Round(g.Average(x => x.Calificacion), 1), Total = g.Count() }).ToList();
            var productos = visibles.Where(r => r.IdProducto != null).GroupBy(r => r.IdProducto!.Value)
                .Select(g => new ResumenItemResenaDto { Id = g.Key, Promedio = Math.Round(g.Average(x => x.Calificacion), 1), Total = g.Count() }).ToList();
            return Ok(new ResumenResenasDto { PromedioGeneral = promedio, Total = total, Servicios = servicios, Productos = productos });
        }

        [HttpGet("Servicio/{idServicio:int}")]
        public async Task<ActionResult<List<ResenaResponseDto>>> PorServicio(int idServicio)
        {
            var data = await _context.Resenas.Where(r => r.Estado == "VISIBLE" && r.IdServicio == idServicio)
                .Include(r => r.IdUsuarioNavigation).ThenInclude(u => u.IdClienteNavigation)
                .Include(r => r.IdServicioNavigation).Include(r => r.IdProductoNavigation)
                .OrderByDescending(r => r.Fecha).ToListAsync();
            return Ok(data.Select(Map).ToList());
        }

        [HttpGet("Producto/{idProducto:int}")]
        public async Task<ActionResult<List<ResenaResponseDto>>> PorProducto(int idProducto)
        {
            var data = await _context.Resenas.Where(r => r.Estado == "VISIBLE" && r.IdProducto == idProducto)
                .Include(r => r.IdUsuarioNavigation).ThenInclude(u => u.IdClienteNavigation)
                .Include(r => r.IdServicioNavigation).Include(r => r.IdProductoNavigation)
                .OrderByDescending(r => r.Fecha).ToListAsync();
            return Ok(data.Select(Map).ToList());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] ResenaCreateDto dto)
        {
            var usuario = await ObtenerUsuarioLogueado();
            if (usuario == null) return Unauthorized();

            var tieneServicio = dto.IdServicio.HasValue;
            var tieneProducto = dto.IdProducto.HasValue;
            if (tieneServicio == tieneProducto) return BadRequest(new { mensaje = "Debe seleccionar un servicio o un producto" });
            if (dto.Calificacion < 1 || dto.Calificacion > 5) return BadRequest(new { mensaje = "La calificaci?n debe estar entre 1 y 5" });
            var comentario = (dto.Comentario ?? "").Trim();
            if (comentario.Length < 5 || comentario.Length > 500) return BadRequest(new { mensaje = "El comentario debe tener entre 5 y 500 caracteres" });

            if (tieneServicio)
            {
                if (!await _context.Servicios.AnyAsync(s => s.IdServicios == dto.IdServicio)) return BadRequest(new { mensaje = "Servicio no v?lido" });
                if (await _context.Resenas.AnyAsync(r => r.IdUsuario == usuario.IdUsuario && r.IdServicio == dto.IdServicio)) return BadRequest(new { mensaje = "Ya dejaste una rese?a para este servicio" });
            }
            else
            {
                if (!await _context.Productos.AnyAsync(p => p.IdProducto == dto.IdProducto)) return BadRequest(new { mensaje = "Producto no v?lido" });
                if (await _context.Resenas.AnyAsync(r => r.IdUsuario == usuario.IdUsuario && r.IdProducto == dto.IdProducto)) return BadRequest(new { mensaje = "Ya dejaste una rese?a para este producto" });
            }

            var resena = new Resena
            {
                IdUsuario = usuario.IdUsuario,
                IdServicio = dto.IdServicio,
                IdProducto = dto.IdProducto,
                Calificacion = dto.Calificacion,
                Comentario = comentario,
                Fecha = DateTime.Now,
                Estado = "VISIBLE"
            };
            _context.Resenas.Add(resena);
            await _context.SaveChangesAsync();
            await _context.Entry(resena).Reference(r => r.IdUsuarioNavigation).LoadAsync();
            await _context.Entry(resena.IdUsuarioNavigation).Reference(u => u.IdClienteNavigation).LoadAsync();
            if (resena.IdServicio != null) await _context.Entry(resena).Reference(r => r.IdServicioNavigation).LoadAsync();
            if (resena.IdProducto != null) await _context.Entry(resena).Reference(r => r.IdProductoNavigation).LoadAsync();
            return StatusCode(201, Map(resena));
        }
    }
}
