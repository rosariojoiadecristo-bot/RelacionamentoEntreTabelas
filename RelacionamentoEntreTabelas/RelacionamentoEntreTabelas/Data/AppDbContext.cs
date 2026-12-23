using Microsoft.EntityFrameworkCore;
using RelacionamentoEntreTabelas.Models;

namespace RelacionamentoEntreTabelas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<CasaModel> Casas { get; set; }
        public DbSet<EnderecoModel> Enderecos { get; set; }
        public DbSet<QuartoModel> Quartos { get; set; }
        public DbSet<MoradorModel> Moradores { get; set; }

    }
}
