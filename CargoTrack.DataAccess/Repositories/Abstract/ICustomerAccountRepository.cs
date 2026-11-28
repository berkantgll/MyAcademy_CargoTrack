
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Abstract;

public interface ICustomerAccountRepository
{
    Task<Customer?> GetByIdAsync(Guid id);

    void Add(Customer customer);

    Task<int> SaveChangesAsync();

    Task<bool> ExecuteInTransactionAsync(
        Func<Task<bool>> operation);
}
