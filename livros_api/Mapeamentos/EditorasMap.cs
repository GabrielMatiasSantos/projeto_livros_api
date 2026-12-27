using livros_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace livros_api.Mapeamentos
{
    public class EditorasMap : IEntityTypeConfiguration<EditorasModel>
    {
        public void Configure(EntityTypeBuilder<EditorasModel> builder)
        {
            builder.ToTable("tb_editoras");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).HasColumnType("VARCHAR(30)").IsRequired();
        }
    }
}
