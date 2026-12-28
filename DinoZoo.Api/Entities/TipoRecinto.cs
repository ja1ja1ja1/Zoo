using DinoZoo.Api.Enums;

namespace DinoZoo.Api.Entities
{
    public class TipoRecinto
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required TipoAmbiente Terreno { get; set; }
        public required TipoClima Clima { get; set; }
        public required TipoVegetacao Vegetacao { get; set; }
        public required int QtdMaximoDino { get; set; }
        public List<RecintoZoo> Recintos { get; set; } = new();
    }
}
