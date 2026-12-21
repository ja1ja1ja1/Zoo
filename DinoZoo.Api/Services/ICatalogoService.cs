using DinoZoo.Api.DTOs;

namespace DinoZoo.Api.Services
{
    public interface ICatalogoService
    {
        Task<List<EspecieRespostaDto>> ListarEspeciesAsync();
        Task<List<TipoRecintoRespostaDto>> ListarTiposRecintoAsync();
    }
}
