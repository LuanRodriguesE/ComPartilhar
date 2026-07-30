using Microsoft.EntityFrameworkCore;

namespace Compartilhar.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Doacao> TabelaDoacoes { get; set; }
        public DbSet<Doador> TabelaDoadores { get; set; }
        public DbSet<Receptor> TabelaReceptores { get; set; }
        public DbSet<Categoria> TabelaCategorias { get; set; }
        public DbSet<Avaliacao> TabelaAvaliacoes { get; set; }
        
    }
}
