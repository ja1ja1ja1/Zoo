using DinoZoo.Api.Enums;

namespace DinoZoo.Api.DTOs
{
    public record DinossauroRespostaDto(
        int Id,
        string Nome,
        SexoDino Sexo,
        double Peso,
        double Tamanho,
        int EspecieId,
        string NomeEspecie,
        int? RecintoZooId,
        string? NomeRecinto
    );
}
