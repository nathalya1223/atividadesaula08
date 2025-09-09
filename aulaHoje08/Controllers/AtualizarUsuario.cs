using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtualizarUsuarioController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "João", Idade = 25 },
            new Usuario { Id = 2, Nome = "Maria", Idade = 30 }
        };

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Usuario usuarioAtualizado)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuário não encontrado" });
            }

            usuario.Nome = usuarioAtualizado.Nome;
            usuario.Idade = usuarioAtualizado.Idade;

            return Ok(new { mensagem = $"Usuário {usuario.Nome} atualizado com sucesso!" });
        }
    }
    
    public class AtualizarUsuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
    }
}
