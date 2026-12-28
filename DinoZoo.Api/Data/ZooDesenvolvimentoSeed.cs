using DinoZoo.Api.Entities;

namespace DinoZoo.Api.Data
{
    public static class ZooDesenvolvimentoSeed
    {
        public static void Inicializar(
            DinoZooContext context, string nomeZoo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(nomeZoo);

            if (context.Zoos.Any(z => z.Nome == nomeZoo)) return;

            context.Zoos.Add(
                new Zoo { Nome = nomeZoo }
            );

            context.SaveChanges();

        }
    }
}
