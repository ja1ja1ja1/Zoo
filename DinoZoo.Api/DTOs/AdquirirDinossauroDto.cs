using System.ComponentModel.DataAnnotations;

namespace DinoZoo.Api.DTOs
{
    public record AdquirirDinossauroDto(
        [Required(ErrorMessage = "O nome do dinossauro é obrigatório.")]
        [StringLength(50, ErrorMessage = "O nome deve possuir no máximo 50 caracteres.")]
        string Nome,
        [Range(1, int.MaxValue, ErrorMessage = "O identificador de especie deve ser positivo")]
        int EspecieId
    );
}
