using DinoZoo.Api.Common;
using DinoZoo.Api.Data;
using DinoZoo.Api.DTOs;
using DinoZoo.Api.Entities;
using DinoZoo.Api.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DinoZoo.Api.Services
{
    public class DinossauroService : IDinossauroService
    {
        private readonly DinoZooContext _context;
        private static readonly Expression<Func<Dinossauro, DinossauroRespostaDto>>
            ProjecaoDinossauro = d => new DinossauroRespostaDto(
                d.Id,
                d.Nome,
                d.Sexo,
                d.Peso,
                d.Tamanho,
                d.EspecieId,
                d.Especie.Nome,
                d.RecintoZooId,
                d.RecintoZoo != null
                    ? d.RecintoZoo.TipoRecinto.Nome
                    : null
            );
        public DinossauroService(DinoZooContext context)
        {
            _context = context;
        }
        public async Task<List<DinossauroRespostaDto>> ListarDinossaurosAsync(int zooId)
        {
            return await _context.Dinossauros
                .Where(d => d.ZooId == zooId)
                .Select(ProjecaoDinossauro)
                .ToListAsync();
        }

        public async Task<Resultado<DinossauroRespostaDto>> AdquirirDinossauroAsync(int zooId, AdquirirDinossauroDto dto)
        {
            var zooExiste = await _context.Zoos.AnyAsync(z => z.Id == zooId);

            if (!zooExiste) return Resultado<DinossauroRespostaDto>.Falha("Zoo inexistente.", TipoErro.NaoEncontrado);

            //Já obtem dados da Espécie para montar o DTO de resposta sem precisar realizar outra consulta ao banco.
            var especieDino = await _context.Especies
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == dto.EspecieId);

            if (especieDino == null) return Resultado<DinossauroRespostaDto>.Falha("Espécie inexistente.", TipoErro.NaoEncontrado);

            SexoDino sexoDino = SortearSexo();

            Dinossauro dino = new Dinossauro {
                ZooId = zooId,
                Nome = dto.Nome,
                Sexo = sexoDino,
                Peso = SortearValor(especieDino.MinPeso, especieDino.MaxPeso),
                Tamanho = SortearValor(especieDino.MinTamanho, especieDino.MaxTamanho),
                EspecieId = especieDino.Id
            };

            _context.Dinossauros.Add(dino);

            await _context.SaveChangesAsync();

            var resposta = new DinossauroRespostaDto(
                dino.Id,
                dino.Nome,
                dino.Sexo,
                dino.Peso,
                dino.Tamanho,
                dino.EspecieId,
                especieDino.Nome,
                null,
                null
            );

            return Resultado<DinossauroRespostaDto>.Ok(resposta);
        }

        public async Task<Resultado<DinossauroRespostaDto>> ObterDinossauroAsync(int zooId, int id)
        {
            var dino = await _context.Dinossauros
                .Where(d => d.ZooId == zooId && d.Id == id)
                .Select(ProjecaoDinossauro)
                .FirstOrDefaultAsync();

            if (dino == null) return Resultado<DinossauroRespostaDto>.Falha("Dinossauro inexistente", TipoErro.NaoEncontrado);

            return Resultado<DinossauroRespostaDto>.Ok(dino);
        }

        private static double SortearValor(double minimo, double maximo)
        {
            double resultado = Math.Round(minimo + Random.Shared.NextDouble() * (maximo - minimo), 2);

            return resultado;
        }
        private static SexoDino SortearSexo()
        {
            int valor = Random.Shared.Next(0,2);

            return (SexoDino)valor;

        }
    }
}
