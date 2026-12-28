using DinoZoo.Api.Entities;
using DinoZoo.Api.Enums;

namespace DinoZoo.Api.Data
{
    public static class CatalogoSeed
    {
        public static void Inicializar(DinoZooContext context)
        {
            var nomesExistentes = context.Especies
                .Select(e => e.Nome)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Faixas para o jogo: peso em kg e comprimento em metros.
            var catalogo = new List<Especie>
            {
                new Especie
                {
                    Nome = "Tiranossauro Rex",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 5,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 5000,
                    MaxPeso = 8000,
                    MinTamanho = 10,
                    MaxTamanho = 13
                },
                new Especie
                {
                    Nome = "Triceratops",
                    Alimentacao = TipoAlimentacao.Herbivoro,
                    NivelPerigo = 4,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 6000,
                    MaxPeso = 10000,
                    MinTamanho = 8,
                    MaxTamanho = 9
                },
                new Especie
                {
                    Nome = "Estegossauro",
                    Alimentacao = TipoAlimentacao.Herbivoro,
                    NivelPerigo = 3,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 3000,
                    MaxPeso = 5000,
                    MinTamanho = 7,
                    MaxTamanho = 9
                },
                new Especie
                {
                    Nome = "Braquiossauro",
                    Alimentacao = TipoAlimentacao.Herbivoro,
                    NivelPerigo = 3,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 28000,
                    MaxPeso = 45000,
                    MinTamanho = 18,
                    MaxTamanho = 22
                },
                new Especie
                {
                    Nome = "Anquilossauro",
                    Alimentacao = TipoAlimentacao.Herbivoro,
                    NivelPerigo = 4,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 5000,
                    MaxPeso = 8000,
                    MinTamanho = 6,
                    MaxTamanho = 8
                },
                new Especie
                {
                    Nome = "Parassaurolofo",
                    Alimentacao = TipoAlimentacao.Herbivoro,
                    NivelPerigo = 2,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 2500,
                    MaxPeso = 4000,
                    MinTamanho = 8,
                    MaxTamanho = 10
                },
                new Especie
                {
                    Nome = "Velociraptor",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 3,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 12,
                    MaxPeso = 20,
                    MinTamanho = 1.5,
                    MaxTamanho = 2
                },
                new Especie
                {
                    Nome = "Alossauro",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 5,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 1500,
                    MaxPeso = 2500,
                    MinTamanho = 8,
                    MaxTamanho = 10
                },
                new Especie
                {
                    Nome = "Galimimo",
                    Alimentacao = TipoAlimentacao.Onivoro,
                    NivelPerigo = 1,
                    Habitat = TipoAmbiente.Terrestre,
                    MinPeso = 350,
                    MaxPeso = 500,
                    MinTamanho = 5,
                    MaxTamanho = 6
                },
                // Lagoas com margem seca para descanso.
                new Especie
                {
                    Nome = "Espinossauro",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 5,
                    Habitat = TipoAmbiente.Aquatico,
                    MinPeso = 6000,
                    MaxPeso = 9000,
                    MinTamanho = 12,
                    MaxTamanho = 15
                },
                new Especie
                {
                    Nome = "Barionix",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 4,
                    Habitat = TipoAmbiente.Aquatico,
                    MinPeso = 1200,
                    MaxPeso = 2000,
                    MinTamanho = 7.5,
                    MaxTamanho = 10
                },
                // Viveiros com árvores e espaço para voo ou planeio.
                new Especie
                {
                    Nome = "Microraptor",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 2,
                    Habitat = TipoAmbiente.Aereo,
                    MinPeso = 0.6,
                    MaxPeso = 1.4,
                    MinTamanho = 0.7,
                    MaxTamanho = 1
                },
                new Especie
                {
                    Nome = "Arqueoptérix",
                    Alimentacao = TipoAlimentacao.Carnivoro,
                    NivelPerigo = 1,
                    Habitat = TipoAmbiente.Aereo,
                    MinPeso = 0.5,
                    MaxPeso = 1,
                    MinTamanho = 0.45,
                    MaxTamanho = 0.6
                },
            };

            foreach (var especie in catalogo)
            {
                if (nomesExistentes.Add(especie.Nome))
                {
                    context.Especies.Add(especie);
                }
            }

            AdicionarTiposRecinto(context);
            context.SaveChanges();
        }

        private static void AdicionarTiposRecinto(DinoZooContext context)
        {
            var nomesExistentes = context.TiposRecintos
                .Select(t => t.Nome)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var ambientes = new[]
            {
                (Nome: "Planície arborizada", Terreno: TipoAmbiente.Terrestre,
                    Clima: TipoClima.Temperado, Vegetacao: TipoVegetacao.Campestre),
                (Nome: "Lagoa com margens secas", Terreno: TipoAmbiente.Aquatico,
                    Clima: TipoClima.Tropical, Vegetacao: TipoVegetacao.Aquatica),
                (Nome: "Viveiro florestal", Terreno: TipoAmbiente.Aereo,
                    Clima: TipoClima.Tropical, Vegetacao: TipoVegetacao.Florestal)
            };

            int[] capacidades = { 3, 6 };
            foreach (var ambiente in ambientes)
            {
                foreach (var capacidade in capacidades)
                {
                    var nome = $"{ambiente.Nome} ({capacidade} vagas)";
                    if (!nomesExistentes.Add(nome))
                        continue;

                    context.TiposRecintos.Add(new TipoRecinto
                    {
                        Nome = nome,
                        Terreno = ambiente.Terreno,
                        Clima = ambiente.Clima,
                        Vegetacao = ambiente.Vegetacao,
                        QtdMaximoDino = capacidade
                    });
                }
            }
        }
    }
}
