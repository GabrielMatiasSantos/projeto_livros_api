using livros_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace livros_api.Mapeamentos
{
    public class AdministradoresMap : IEntityTypeConfiguration<AdministradoresModel>
    {
        public void Configure(EntityTypeBuilder<AdministradoresModel> builder)
        {
            builder.ToTable("tb_administradores");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).HasColumnType("VARCHAR(50)").IsRequired();

            builder.Property(p => p.Email).HasColumnType("VARCHAR(50)").IsRequired();

            builder.Property(p => p.SenhaHash).HasColumnType("CHAR(64)").IsRequired();

            builder.Property(p => p.Salt).HasColumnType("BINARY(20)").IsRequired();
        }
    }
}
