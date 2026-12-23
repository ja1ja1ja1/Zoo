using DinoZoo.Api.Common;
using DinoZoo.Api.Data;
using DinoZoo.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DinoZoo.Api.Services
{
    public class RecintoService : IRecintoService
    {
        private readonly DinoZooContext _context;
        public RecintoService(DinoZooContext context)
        {
            _context = context;
        }
        public async Task<List<RecintoRespostaDto>> ListarRecintosAsync(int zooId)
        {
            return await _context.RecintosZoo
                .Where(r => r.ZooId == zooId)
                .Select(r => new RecintoRespostaDto(
                    r.Id,
                    r.TipoRecintoId,
                    r.TipoRecinto.Nome,
                    r.TipoRecinto.Terreno,
                    r.TipoRecinto.Clima,
                    r.TipoRecinto.Vegetacao,
                    r.TipoRecinto.QtdMaximoDino,
                    r.Dinossauros.Count
                ))
                .ToListAsync();
        }
        public async Task<Resultado<RecintoRespostaDto>> ObterRecintoAsync(int zooId, int id)
        {
            var recinto = await _context.RecintosZoo
                .Where(r => r.ZooId == zooId && r.Id == id)
                .Select(r => new RecintoRespostaDto(
                    r.Id,
                    r.TipoRecintoId,
                    r.TipoRecinto.Nome,
                    r.TipoRecinto.Terreno,
                    r.TipoRecinto.Clima,
                    r.TipoRecinto.Vegetacao,
                    r.TipoRecinto.QtdMaximoDino,
                    r.Dinossauros.Count
                ))
                .FirstOrDefaultAsync();

            if (recinto == null) return Resultado<RecintoRespostaDto>.Falha("Recinto inexistente", TipoErro.NaoEncontrado);

            return Resultado<RecintoRespostaDto>.Ok(recinto);
        }
        public async Task<Resultado<RecintoRespostaDto>> AdquirirRecintoAsync(int zooId, AdquirirRecintoDto dto)
        {
            var zooExiste = await _context.Zoos
                .AnyAsync(z => z.Id == zooId);
            if (!zooExiste) return Resultado<RecintoRespostaDto>.Falha("Zoo inexistente.", TipoErro.NaoEncontrado);


            //Já obtem dados do tipo de recinto para montar o DTO de resposta sem precisar realizar outra consulta ao banco.
            var tipoRecinto = await _context.TiposRecintos
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == dto.TipoRecintoId);

            if(tipoRecinto == null) return Resultado<RecintoRespostaDto>.Falha("Tipo de recinto inexistente.", TipoErro.Validacao);

            RecintoZoo recinto = new RecintoZoo { ZooId = zooId, TipoRecintoId = tipoRecinto.Id };

            _context.RecintosZoo.Add(recinto);

            await _context.SaveChangesAsync();

            var resposta = new RecintoRespostaDto(
                recinto.Id,
                recinto.TipoRecintoId,
                tipoRecinto.Nome,
                tipoRecinto.Terreno,
                tipoRecinto.Clima,
                tipoRecinto.Vegetacao,
                tipoRecinto.QtdMaximoDino,
                0
            );

            return Resultado<RecintoRespostaDto>.Ok(resposta);
        }
    }
}
