using Microsoft.EntityFrameworkCore;

namespace TicketSale.Data;

public class UnitOfWork(TicketSaleDbContext contexto) : IUnitOfWork
{
    public void SaveChanges()
    {
        contexto.SaveChanges();
    }

    public void ExecuteInTransaction(Action operation)
    {
        using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = contexto.Database.BeginTransaction();
        try
        {
            operation();
            contexto.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
