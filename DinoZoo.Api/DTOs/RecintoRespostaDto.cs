using DinoZoo.Api.Enums;

namespace DinoZoo.Api.DTOs
{
    public record RecintoRespostaDto(
        int Id,
        int TipoRecintoId,
        string Nome,
        TipoAmbiente Terreno,
        TipoClima Clima,
        TipoVegetacao Vegetacao,
        int CapacidadeMaxima,
        int QuantidadeDinossauros
    );
}
