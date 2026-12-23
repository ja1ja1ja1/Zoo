using DinoZoo.Api.Common;
using DinoZoo.Api.DTOs;

namespace DinoZoo.Api.Services
{
    public interface IRecintoService
    {
        Task<List<RecintoRespostaDto>> ListarRecintosAsync(int zooId);
        Task<Resultado<RecintoRespostaDto>> AdquirirRecintoAsync(int zooId, AdquirirRecintoDto dto);
        Task<Resultado<RecintoRespostaDto>> ObterRecintoAsync(int zooId, int id);

    }
}
