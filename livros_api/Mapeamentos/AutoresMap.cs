using livros_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace livros_api.Mapeamentos
{
    public class AutoresMap : IEntityTypeConfiguration<AutoresModel>
    {
        public void Configure(EntityTypeBuilder<AutoresModel> builder)
        {
            builder.ToTable("tb_autores");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).HasColumnType("VARCHAR(50)").IsRequired();
        }
    }
}
