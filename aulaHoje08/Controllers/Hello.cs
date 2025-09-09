using Microsoft.AspNetCore.Mvc;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("hello")]
    public class HelloController : ControllerBase
    {
        // GET hello
        [HttpGet]
        public IActionResult GetMensagem()
        {
            var resposta = new { mensagem = "ola, mundo!" };
            return Ok(resposta);
        }

        // GET hello/apresentar/{nome}
        [HttpGet("apresentar/{nome}")]
        public IActionResult Apresentar(string nome)
        {
            var resposta = new { mensagem = $"ola, meu nome é {nome}" };
            return Ok(resposta);
        }
    }
}


