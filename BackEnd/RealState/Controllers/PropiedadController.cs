using Microsoft.AspNetCore.Mvc;
using RealState.Services;

namespace RealState.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropiedadController : ControllerBase
    {
        private readonly PropiedadService _service;

        public PropiedadController(PropiedadService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var lista = _service.Listar();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var propiedad = _service.ObtenerPorId(id);
            if (propiedad == null)
                return NotFound();

            return Ok(propiedad);
        }
    }
}
