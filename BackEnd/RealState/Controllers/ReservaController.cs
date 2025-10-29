using Microsoft.AspNetCore.Mvc;
using RealState.Services;

namespace RealState.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservaController : ControllerBase
    {
        private readonly ReservaService _service;

        public ReservaController(ReservaService service)
        {
            _service = service;
        }

        [HttpGet("ical")]
        public IActionResult ObtenerDesdeIcal([FromQuery] string ruta)
        {
            if (string.IsNullOrEmpty(ruta))
                return BadRequest("Debe proporcionar la ruta del archivo .ics");

            var reservas = _service.ObtenerReservasDesdeIcal(ruta);
            return Ok(reservas);
        }
    }
}
