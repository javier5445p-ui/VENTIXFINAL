using Microsoft.EntityFrameworkCore;

namespace TicketSale.Data;

// Contexto específico para que EF Core mantenga migraciones independientes de SQLite.
public sealed class TicketSaleSqliteDbContext(DbContextOptions<TicketSaleSqliteDbContext> options)
    : TicketSaleDbContext(options)
{
}
