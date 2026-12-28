using DinoZoo.Api.Enums;

namespace DinoZoo.Api.DTOs
{
    public record EspecieRespostaDto
    (
        int Id,
        string Nome,
        TipoAlimentacao Alimentacao,
        int NivelPerigo,
        TipoAmbiente Habitat,
        double MinPeso,
        double MaxPeso,
        double MinTamanho,
        double MaxTamanho
    );
}
