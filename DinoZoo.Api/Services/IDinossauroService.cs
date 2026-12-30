using DinoZoo.Api.Common;
using DinoZoo.Api.DTOs;

namespace DinoZoo.Api.Services
{
    public interface IDinossauroService
    {
        Task<List<DinossauroRespostaDto>> ListarDinossaurosAsync(int zooId);
        Task<Resultado<DinossauroRespostaDto>> MoverDinossauroAsync(int zooId, int id, MoverDinossauroDto dto);
        Task<Resultado<DinossauroRespostaDto>> ObterDinossauroAsync(int zooId, int id);
        Task<Resultado<DinossauroRespostaDto>> AdquirirDinossauroAsync(int zooId, AdquirirDinossauroDto dto);
    }
}
