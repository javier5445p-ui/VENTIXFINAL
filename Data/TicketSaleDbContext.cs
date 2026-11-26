using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TicketSale.Modelos;

namespace TicketSale.Data;

// Contexto base para la aplicación y sus migraciones SQLite.
public class TicketSaleDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<TipoTicket> TiposTicket => Set<TipoTicket>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<TicketEmitido> TicketsEmitidos => Set<TicketEmitido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Las fechas se guardan en UTC. Al leerlas se marcan como UTC para que el JSON siga saliendo con "Z".
        ValueConverter<DateTime, DateTime> fechaUtc = new(
            valor => valor,
            valor => DateTime.SpecifyKind(valor, DateTimeKind.Utc));

        modelBuilder.Entity<Evento>().Property(e => e.Fecha).HasConversion(fechaUtc);
        modelBuilder.Entity<Venta>().Property(v => v.Fecha).HasConversion(fechaUtc);

        modelBuilder.Entity<Cliente>(entidad =>
        {
            entidad.ToTable(tabla => tabla.HasCheckConstraint(
                "CK_Clientes_Rol", "[Rol] IN ('Administrador', 'Cliente')"));
            entidad.HasKey(c => c.Id);
            entidad.Property(c => c.Id).HasMaxLength(20);
            entidad.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
            entidad.Property(c => c.Correo).HasMaxLength(256).IsRequired();
            entidad.Property(c => c.PasswordHash).HasMaxLength(200).IsRequired();
            entidad.Property(c => c.Rol).HasMaxLength(20).IsRequired();
            entidad.HasIndex(c => c.Correo).IsUnique();
        });

        modelBuilder.Entity<Evento>(entidad =>
        {
            entidad.HasKey(e => e.Id);
            entidad.Property(e => e.Id).HasMaxLength(20);
            entidad.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entidad.Property(e => e.Descripcion).HasMaxLength(500).IsRequired();
            entidad.Property(e => e.Lugar).HasMaxLength(100).IsRequired();
            entidad.Property(e => e.Categoria).HasMaxLength(50).IsRequired();
            entidad.HasIndex(e => new { e.Activo, e.Fecha });
        });

        modelBuilder.Entity<TipoTicket>(entidad =>
        {
            entidad.ToTable(tabla =>
            {
                tabla.HasCheckConstraint("CK_TiposTicket_Precio", "[Precio] >= 0");
                tabla.HasCheckConstraint("CK_TiposTicket_StockInicial", "[StockInicial] >= 0");
                tabla.HasCheckConstraint("CK_TiposTicket_StockDisponible", "[StockDisponible] >= 0");
            });
            entidad.HasKey(t => t.Id);
            entidad.Property(t => t.Id).HasMaxLength(20);
            entidad.Property(t => t.EventoId).HasMaxLength(20);
            entidad.Property(t => t.Nombre).HasMaxLength(50).IsRequired();
            entidad.HasOne<Evento>()
                .WithMany()
                .HasForeignKey(t => t.EventoId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasIndex(t => t.EventoId);
        });

        modelBuilder.Entity<Venta>(entidad =>
        {
            entidad.ToTable(tabla =>
            {
                tabla.HasCheckConstraint("CK_Ventas_Cantidad", "[Cantidad] > 0");
                tabla.HasCheckConstraint("CK_Ventas_Estado", "[Estado] IN ('Pagado', 'Cancelada')");
            });
            entidad.HasKey(v => v.Id);
            entidad.Property(v => v.Id).HasMaxLength(20);
            entidad.Property(v => v.ClienteId).HasMaxLength(20);
            entidad.Property(v => v.TipoTicketId).HasMaxLength(20);
            entidad.Property(v => v.EventoNombre).HasMaxLength(100).IsRequired();
            entidad.Property(v => v.TipoTicketNombre).HasMaxLength(50).IsRequired();
            entidad.Property(v => v.Estado).HasMaxLength(20).IsRequired();
            entidad.HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasOne<TipoTicket>()
                .WithMany()
                .HasForeignKey(v => v.TipoTicketId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasIndex(v => new { v.ClienteId, v.Fecha });
        });

        modelBuilder.Entity<TicketEmitido>(entidad =>
        {
            entidad.ToTable(tabla =>
                tabla.HasCheckConstraint("CK_TicketsEmitidos_Estado", "[Estado] IN ('Valido', 'Anulado')"));
            entidad.HasKey(t => t.Id);
            entidad.Property(t => t.Id).HasMaxLength(20);
            entidad.Property(t => t.VentaId).HasMaxLength(20);
            entidad.Property(t => t.ClienteId).HasMaxLength(20);
            entidad.Property(t => t.EventoNombre).HasMaxLength(100).IsRequired();
            entidad.Property(t => t.TipoTicketNombre).HasMaxLength(50).IsRequired();
            entidad.Property(t => t.Codigo).HasMaxLength(20).IsRequired();
            entidad.Property(t => t.Estado).HasMaxLength(20).IsRequired();
            entidad.HasOne<Venta>()
                .WithMany(v => v.Tickets)
                .HasForeignKey(t => t.VentaId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(t => t.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasIndex(t => t.Codigo).IsUnique();
            entidad.HasIndex(t => t.VentaId);
            entidad.HasIndex(t => t.ClienteId);
        });
    }
}
