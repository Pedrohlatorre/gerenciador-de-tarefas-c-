using GerenciadorDeTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Context
{
    public class GdtContext : DbContext
    {
        public GdtContext(DbContextOptions<GdtContext> options) : base(options)
        {

        }
        public DbSet<List> Listas { get; set; }
        public DbSet<Card> Cartoes { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
    }
}
