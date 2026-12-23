using DinoZoo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DinoZoo.Api.Controllers
{
    [ApiController]
    [Route("catalogo")]
    public class CatalogoController : ControllerBase
    {
        private readonly ICatalogoService _catalogo;
        public CatalogoController(ICatalogoService catalogo)
        {
            _catalogo = catalogo;
        }
        [HttpGet("especies")]
        public async Task<IActionResult> ListarEspecies()
        {
            var especies = await _catalogo.ListarEspeciesAsync();

            return Ok(especies);

        }
        [HttpGet("recintos")]
        public async Task<IActionResult> ListarRecintos()
        {
            var recintos = await _catalogo.ListarTiposRecintoAsync();

            return Ok(recintos);

        }
    }
}
