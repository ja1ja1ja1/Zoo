using DinoZoo.Api.Enums;

namespace DinoZoo.Api.Entities
{
    public class Especie
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required TipoAlimentacao Alimentacao { get; set; }
        public required int NivelPerigo { get; set; }
        public required TipoAmbiente Habitat { get; set; }
        public required double MinPeso { get; set; }
        public required double MaxPeso { get; set; }
        public required double MinTamanho { get; set; }
        public required double MaxTamanho { get; set; }
        public List<Dinossauro> Dinossauros { get; set; } = new();
    }
}
