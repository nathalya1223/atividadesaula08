using System;
using Microsoft.AspNetCore.Mvc;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {
        [HttpGet("ObterDataHoraAtual")]
        public IActionResult ObterDataHoraAtual()
        {
            var obj = new
            {
                Data = DateTime.Now.ToLongDateString(),
                Hora = DateTime.Now.ToShortTimeString(),
            };
            return Ok(obj);
        }

        [HttpGet("Apresentar/{nome}")]
        public IActionResult Apresentar(string nome)
        {
            string mensagem = $"Olá, meu nome é {nome}";
            return Ok(new { mensagem });
        }
        [HttpGet("CalcularIdade")]
        public IActionResult CalcularIdade([FromQuery] string nome, [FromQuery] DateTime dataNascimento)
        {
            var hoje = DateTime.Today;
            int idade = hoje.Year - dataNascimento.Year;

            if (dataNascimento.Date > hoje.AddYears(-idade)) idade--;

            var resultado = new
            {
                Nome = nome,
                Idade = idade
            };

            return Ok(resultado);
        }
        
    }
}
