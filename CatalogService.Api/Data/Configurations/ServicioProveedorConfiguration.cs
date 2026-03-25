using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CatalogService.Api.Data.Configurations;

public sealed class ServicioProveedorConfiguration : IEntityTypeConfiguration<ServicioProveedor>
{
    public void Configure(EntityTypeBuilder<ServicioProveedor> builder)
    {
        builder.ToTable("servicios_proveedor");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();

        builder.Property(x => x.TipoServicioId).IsRequired();
        builder.Property(x => x.ProveedorId).IsRequired();

        builder.Property(x => x.PrecioBase).HasPrecision(10, 2).IsRequired();

        builder.Property(x => x.Estado)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnType("timestamp")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => new { x.TipoServicioId, x.ProveedorId }).IsUnique();

        builder.HasOne(x => x.TipoServicio)
            .WithMany(x => x.ServiciosProveedor)
            .HasForeignKey(x => x.TipoServicioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

