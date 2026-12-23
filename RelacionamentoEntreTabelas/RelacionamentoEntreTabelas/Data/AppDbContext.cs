using Microsoft.EntityFrameworkCore;
using RelacionamentoEntreTabelas.Models;

namespace RelacionamentoEntreTabelas.Data
{
    public class AppDbContex : DbContext
    {
        public AppDbContex(DbContextOptions<AppDbContex> options) : base(options)
        {
            
        }

        public DbSet<CasaModel> Casas { get; set; }
        public DbSet<EnderecoModel> Enderecos { get; set; }
        public DbSet<MoradorModel> Moradores { get; set; }
    }
}
