namespace DinoZoo.Api.Entities
{
    public class Zoo
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public List<Dinossauro> Dinossauros { get; set; } = new();
        public List<RecintoZoo> Recintos { get; set; } = new();
    }
}
