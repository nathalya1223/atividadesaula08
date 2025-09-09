using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeletarUsuarioController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "João", Idade = 25 },
            new Usuario { Id = 2, Nome = "Maria", Idade = 30 }
        };

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuário não encontrado" });
            }

            usuarios.Remove(usuario);

            return Ok(new { mensagem = $"Usuário {usuario.Nome} removido com sucesso!" });
        }
    }

    // Modelo correto para usuário
    public class DeletarUsuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
    }
}
