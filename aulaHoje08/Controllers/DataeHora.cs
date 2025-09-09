using Microsoft.AspNetCore.Mvc;
using System;

namespace aulaHoje08.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DataeHoraController : ControllerBase
    {
        [HttpGet("DataHora")]
        public IActionResult GetDataHora()
        {
            string data = DateTime.Now.ToLongDateString();
            string hora = DateTime.Now.ToShortTimeString();

            return Ok(new
            {
                data,
                hora
            });
        }
    }
}
