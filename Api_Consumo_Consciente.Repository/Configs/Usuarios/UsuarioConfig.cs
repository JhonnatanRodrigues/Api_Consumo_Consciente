using Api_Consumo_Consciente.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api_Consumo_Consciente.Repository.Configs.Usuarios;
public class UsuarioConfig : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("TB_Usuarios");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("IdUsuario")
            .IsRequired();

        builder.Property(p => p.Nome)
            .HasColumnName("Nome")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.UserLogin)
            .HasColumnName("Usuario")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.Senha)
            .HasColumnName("Senha")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(p => p.UrlImagem)
            .HasColumnName("urlImagem")
            .HasMaxLength(255);

        builder.Property(p => p.TarifaKws)
            .HasColumnName("tarifaKws")
            .HasPrecision(10,4)
            .IsRequired();

    }
}