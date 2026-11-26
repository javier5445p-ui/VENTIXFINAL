namespace TicketSale.Data;

public interface IUnitOfWork
{
    void SaveChanges();
    void ExecuteInTransaction(Action operation);
}
