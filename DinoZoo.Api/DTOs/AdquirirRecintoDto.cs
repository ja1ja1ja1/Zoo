using System.ComponentModel.DataAnnotations;

namespace DinoZoo.Api.DTOs
{
    public record AdquirirRecintoDto(
        [Range(1, int.MaxValue,
            ErrorMessage = "O identificador do tipo de recinto deve ser positivo.")]
        int TipoRecintoId    
    );
}
