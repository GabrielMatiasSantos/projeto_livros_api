using livros_api.Mapeamentos;
using livros_api.Models;
using Microsoft.EntityFrameworkCore;

namespace livros_api.Banco_de_dados
{
    public class LivrosContext: DbContext
    {
        public LivrosContext(DbContextOptions options) : base(options)
        {
        }

        
        public DbSet<AdministradoresModel> Administradores { get; set; }

        public DbSet<AutoresModel> Autores { get; set; }

        public DbSet<EditorasModel> Editoras {  get; set; }

        public DbSet<LivrosModel> Livros { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AdministradoresMap());
            modelBuilder.ApplyConfiguration(new AutoresMap());
            modelBuilder.ApplyConfiguration(new EditorasMap());
            modelBuilder.ApplyConfiguration(new LivrosMap());
        }
    }
}
