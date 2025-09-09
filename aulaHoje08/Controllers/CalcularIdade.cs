using Microsoft.AspNetCore.Mvc;
using System;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalcularIdadeController : ControllerBase
    {
        [HttpGet("idade/{nome}/{dataNascimento}")]
        public IActionResult CalcularIdade(string nome, DateTime dataNascimento)
        {
            int idade = DateTime.Now.Year - dataNascimento.Year;
            
            if (dataNascimento.Date > DateTime.Now.Date.AddYears(-idade))
            {
                idade--;
            }

            return Ok(new
            {
                Nome = nome,
                Idade = idade
            });
        }
    }
}
