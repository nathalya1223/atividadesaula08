using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace aulaHoje08.Controllers
{
    public class UsuarioId
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "João" },
            new Usuario { Id = 2, Nome = "Maria" }
        };

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuario não encontrado" });
            }

            return Ok(usuario);
        }
    }
}
