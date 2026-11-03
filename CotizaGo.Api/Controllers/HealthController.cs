using Microsoft.AspNetCore.Mvc;

namespace CotizaGo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                nombre = "CotizaGo API",
                estado = "Activo",
                version = "1.0.0",
                mensaje = "API funcionando correctamente",
                fecha = DateTime.UtcNow
            });
        }
    }
}
