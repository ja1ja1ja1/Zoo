using DinoZoo.Api.DTOs;
using DinoZoo.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DinoZoo.Api.Controllers
{
    [ApiController]
    [Route("dinossauros")]
    public class DinossaurosController : ApiControllerBase
    {
        private readonly IZooAtualService _zooAtualService;
        private readonly IDinossauroService _dinossauroService;
        public DinossaurosController(IDinossauroService dinossauroService,
            IZooAtualService zooAtualService)
        {
            _zooAtualService = zooAtualService;
            _dinossauroService = dinossauroService;
        }
        [HttpGet]
        public async Task<IActionResult> ListarDinossauros()
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var lista = await _dinossauroService.ListarDinossaurosAsync(zooId);

            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterDinossauro([FromRoute][Range(1, int.MaxValue, ErrorMessage = "O identificador do dinosauro deve ser positivo.")] int id)
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var resultado = await _dinossauroService.ObterDinossauroAsync(zooId, id);

            if (!resultado.Sucesso)
            {
                return TratarErro(resultado.TipoErro, resultado.Erro);
            }

            return Ok(resultado.Dados);
        }
        [HttpPost]
        public async Task<IActionResult> AdquirirDinossauro([FromBody] AdquirirDinossauroDto dto)
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var resultado = await _dinossauroService.AdquirirDinossauroAsync(zooId, dto);



            if (!resultado.Sucesso)
            {
                return TratarErro(resultado.TipoErro, resultado.Erro);
            }


            return CreatedAtAction(
                nameof(ObterDinossauro),
                new { id = resultado.Dados!.Id },
                resultado.Dados
            );

        }
        [HttpPut("{id:int}/recinto")]
        public async Task<IActionResult> MoverDinossauro([FromRoute][Range(1, int.MaxValue,
            ErrorMessage = "O identificador do dinossauro deve ser positivo.")] int id, [FromBody] MoverDinossauroDto dto)
        {
            int zooId = await _zooAtualService.ObterZooIdAsync();

            var resultado = await _dinossauroService.MoverDinossauroAsync(zooId, id, dto);

            if (!resultado.Sucesso)
            {
                return TratarErro(resultado.TipoErro, resultado.Erro);
            }

            return Ok(resultado.Dados);

        }
    }
}
