using DinoZoo.Api.Data;
using DinoZoo.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DinoZoo.Api.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly DinoZooContext _context;
        public CatalogoService(DinoZooContext context)
        {
            _context = context;
        }
        public Task<List<EspecieRespostaDto>> ListarEspeciesAsync()
        {
            return _context.Especies
                .Select(e => new EspecieRespostaDto(
                    e.Id, e.Nome, e.Alimentacao, e.NivelPerigo, e.Habitat, e.MinPeso, e.MaxPeso, e.MinTamanho, e.MaxTamanho
                    ))
                .ToListAsync();


        }
        public Task<List<TipoRecintoRespostaDto>> ListarTiposRecintoAsync()
        {
            return _context.TiposRecintos
                .Select(r => new TipoRecintoRespostaDto(
                    r.Id, r.Nome, r.Terreno, r.Clima, r.Vegetacao, r.QtdMaximoDino
                    ))
                .ToListAsync();


        }
    }
}
