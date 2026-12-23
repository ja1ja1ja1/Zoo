using DinoZoo.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DinoZoo.Api.Services
{
    public class ZooAtualDevService : IZooAtualService
    {
        private readonly IConfiguration _configuration;
        private readonly DinoZooContext _context;

        public ZooAtualDevService(IConfiguration configuration, DinoZooContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        public async Task<int> ObterZooIdAsync()
        {
            var zooNome = _configuration.GetValue<string?>("Desenvolvimento:NomeZoo");

            if (string.IsNullOrWhiteSpace(zooNome)) throw new InvalidOperationException("A configuração 'Desenvolvimento:NomeZoo' deve estar preenchida.");

            var zooId = await _context.Zoos
                .Where(z => z.Nome == zooNome)
                .Select(z => (int?)z.Id)
                .SingleOrDefaultAsync();

            if (zooId == null) throw new InvalidOperationException("Zoo não existe");

            return zooId.Value;
        }
    }
}
