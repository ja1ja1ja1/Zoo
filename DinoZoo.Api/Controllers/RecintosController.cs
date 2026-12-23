using DinoZoo.Api.Common;
using DinoZoo.Api.DTOs;
using DinoZoo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DinoZoo.Api.Controllers
{
    [ApiController]
    [Route("recintos")]
    public class RecintosController : ControllerBase
    {
        private readonly IZooAtualService _zooAtualService;
        private readonly IRecintoService _recintoService;

        public RecintosController(
            IRecintoService recintoService,
            IZooAtualService zooAtualService)
        {
            _zooAtualService = zooAtualService;
            _recintoService = recintoService;
        }

        
        [HttpGet]
        public async Task<IActionResult> ListarRecintos()
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var lista = await _recintoService.ListarRecintosAsync(zooId);

            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterRecinto([FromRoute] int id)
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var resultado = await _recintoService.ObterRecintoAsync(zooId, id);

            if (!resultado.Sucesso)
            {
                return resultado.TipoErro switch
                {
                    TipoErro.Validacao => BadRequest(resultado.Erro),
                    TipoErro.NaoEncontrado => NotFound(resultado.Erro),
                    TipoErro.Conflito => Conflict(resultado.Erro),
                    _ => StatusCode(500)
                };
            }

            return Ok(resultado.Dados);
        }
        [HttpPost]
        public async Task<IActionResult> AdquirirRecinto([FromBody] AdquirirRecintoDto dto)
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var resultado = await _recintoService.AdquirirRecintoAsync(zooId, dto);



            if (!resultado.Sucesso)
            {
                return resultado.TipoErro switch
                {
                    TipoErro.Validacao => BadRequest(resultado.Erro),
                    TipoErro.NaoEncontrado => NotFound(resultado.Erro),
                    TipoErro.Conflito => Conflict(resultado.Erro),
                    _ => StatusCode(500)
                };
            }
                
                
            return CreatedAtAction( 
                nameof(ObterRecinto),
                new { id = resultado.Dados!.Id },
                resultado.Dados
            );

        }
    }
}
