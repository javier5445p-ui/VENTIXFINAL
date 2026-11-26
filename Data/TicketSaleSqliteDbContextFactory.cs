using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketSale.Data;

public sealed class TicketSaleSqliteDbContextFactory
    : IDesignTimeDbContextFactory<TicketSaleSqliteDbContext>
{
    public TicketSaleSqliteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TicketSaleSqliteDbContext>()
            .UseSqlite("Data Source=ventix.db")
            .Options;

        return new TicketSaleSqliteDbContext(options);
    }
}
