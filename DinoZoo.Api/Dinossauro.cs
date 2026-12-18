namespace DinoZoo.Api
{
    public class Dinossauro
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required SexoDino Sexo { get; set; }
        public required double Tamanho { get; set; }
        public required double Peso { get; set; }
        public required int EspecieId { get; set; }
        public Especie Especie { get; set; } = null!;
        public required int ZooId { get; set; }
        public Zoo Zoo { get; set; } = null!;
        public int? RecintoZooId { get; set; }
        public RecintoZoo? RecintoZoo { get; set; }

    }

    public enum SexoDino
    {
        Macho = 0,
        Femea = 1
    }
}
