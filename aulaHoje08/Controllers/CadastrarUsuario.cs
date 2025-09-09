using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace aulaHoje08.Controllers
{
    public class Usuario
    {
        public int Id { get; set; } 
        public string Nome { get; set; }
        public int Idade { get; set; }
    }

    [ApiController]
    [Route("usuario")]
    public class CadastrarUsuarioController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>();
        private static int proximoId = 1;

        // POST /usuario/cadastrar
        [HttpPost("cadastrar")]
        public IActionResult Cadastrar([FromBody] Usuario usuario)
        {
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Nome) || usuario.Idade <= 0)
            {
                return BadRequest(new { mensagem = "Dados do usuário inválidos." });
            }

            usuario.Id = proximoId++;
            usuarios.Add(usuario);

            return Ok(new
            {
                mensagem = $"usuario {usuario.Nome} cadastrada com sucesso!"
            });
        }
    }
}
