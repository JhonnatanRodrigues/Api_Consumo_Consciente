using Api_Consumo_Consciente.Domain.ConsumoDispositivos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api_Consumo_Consciente.Repository.Configs.ConsumoDispositivos;

public class ConsumoDispositivoConfig : IEntityTypeConfiguration<ConsumoDispositivo>
{
    public void Configure(EntityTypeBuilder<ConsumoDispositivo> builder)
    {
        builder.ToTable("TB_DispositivoConsumos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("IdDispositivoConsumo")
            .IsRequired();

        builder.Property(p => p.IdUser)
            .HasColumnName("IdUsuario")
            .IsRequired();

        builder.Property(p => p.CodigoDispositivo)
            .HasColumnName("IdDispositivo")
            .IsRequired();

        builder.Property(p => p.ConsumoKws)
            .HasColumnName("ConsumoKws")
            .HasPrecision(10,4)
            .IsRequired();

        builder.Property(p => p.DataHoraRegistrado)
            .HasColumnName("DataHoraObtido")
            .IsRequired();

        builder.HasOne(p => p.Dispositivo)
            .WithMany()
            .HasForeignKey(p => p.CodigoDispositivo);

    }
}