using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace aulaHoje08.Controllers
{
    public class ListarUsuarioUsuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
    }

    [ApiController]
    [Route("usuario")]
    public class ListarUsuario : ControllerBase
    {
        private static List<ListarUsuarioUsuario> usuarios = new List<ListarUsuarioUsuario>()
        {
            new ListarUsuarioUsuario { Id = 1, Nome = "Ana", Idade = 22 },
            new ListarUsuarioUsuario { Id = 2, Nome = "Carlos", Idade = 30 }
        };

        [HttpGet("listar")]
        public IActionResult Listar()
        {
            return Ok(usuarios);
        }
    }
}
