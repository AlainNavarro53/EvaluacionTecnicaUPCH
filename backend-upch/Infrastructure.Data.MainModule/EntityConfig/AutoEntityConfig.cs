using Domain.MainModule.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.MainModule.EntityConfig;

public class AutoEntityConfig : IEntityTypeConfiguration<Auto>
{
    public void Configure(EntityTypeBuilder<Auto> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(e => e.Marca)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Modelo)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Año)
            .IsRequired();

        builder.Property(e => e.TipoAuto)
            .HasMaxLength(50);

        builder.Property(e => e.CantidadAsientos);

        builder.Property(e => e.Color)
            .HasMaxLength(50);

        builder.Property(e => e.Vin)
            .HasMaxLength(50);

        builder.Property(e => e.Precio)
            .HasColumnType("decimal(12,2)");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnType("DATETIME2");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasColumnType("DATETIME2");

        // Índice único para VIN si es necesario (opcional, pero puede ser útil)
        builder.HasIndex(e => e.Vin)
            .IsUnique()
            .HasFilter("[Vin] IS NOT NULL");
    }
}

