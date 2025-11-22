using Api_Consumo_Consciente.Domain.Dispositivos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api_Consumo_Consciente.Repository.Configs.Dispositivos;

public class DispositivoConfig : IEntityTypeConfiguration<Dispositivo>
{
    public void Configure(EntityTypeBuilder<Dispositivo> builder)
    {
        builder.ToTable("TB_Dispositivos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("IdDispositivo")
            .IsRequired();

        builder.Property(p => p.IdUser)
            .HasColumnName("IdUsuario")
            .IsRequired();

        builder.Property(p => p.Nome)
            .HasColumnName("Nome")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Descricao)
            .HasColumnName("Descricao")
            .HasMaxLength(255);

        builder.Property(p => p.UrlImagem)
            .HasColumnName("urlImagem")
            .HasMaxLength(255);

        builder.Property(p => p.CodigoExterno)
            .HasColumnName("codigoDispositivo")
            .HasMaxLength(100)
            .IsRequired();

    }
}