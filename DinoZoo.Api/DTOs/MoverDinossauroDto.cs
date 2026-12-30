using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DinoZoo.Api.DTOs
{

    public record MoverDinossauroDto(
        [Range(1, int.MaxValue,
            ErrorMessage = "O identificador do recinto deve ser positivo.")]
        [property: JsonRequired]
        int? RecintoZooId
    );
}
