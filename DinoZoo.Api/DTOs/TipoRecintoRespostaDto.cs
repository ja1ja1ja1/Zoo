using DinoZoo.Api.Enums;

namespace DinoZoo.Api.DTOs
{
    public record TipoRecintoRespostaDto(
        int Id,
        string Nome,
        TipoAmbiente Terreno,
        TipoClima Clima,
        TipoVegetacao Vegetacao,
        int QtdMaximoDino
    );
}
