namespace DinoZoo.Api.Entities
{
    public class RecintoZoo
    {
        public int Id { get; set; }
        public required int ZooId { get; set; }
        public Zoo Zoo { get; set; } = null!;
        public required int TipoRecintoId { get; set; }
        public TipoRecinto TipoRecinto { get; set; } = null!;
        public List<Dinossauro> Dinossauros { get; set; } = new();
    }
}
