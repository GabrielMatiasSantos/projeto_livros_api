using livros_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace livros_api.Mapeamentos
{
    public class LivrosMap : IEntityTypeConfiguration<LivrosModel>
    {
        public void Configure(EntityTypeBuilder<LivrosModel> builder)
        {
            builder.ToTable("tb_livros");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).HasColumnType("VARCHAR(30)").IsRequired();

            builder.HasOne(p => p.Autor).WithMany(p => p.Livros).HasForeignKey(p => p.AutorFk).IsRequired();

            builder.Property(p => p.DataPublicacao).HasColumnType("DATE").IsRequired();

            builder.HasOne(p => p.Editora).WithMany(p => p.Livros).HasForeignKey(p => p.EditoraFk).IsRequired();

            builder.Property(p => p.Categoria).HasColumnType("INT").IsRequired();

            builder.Property(p => p.Idioma).HasColumnType("INT").IsRequired();

            builder.Property(p => p.Descricao).HasColumnType("VARCHAR(100)").IsRequired();
        }
    }
}
