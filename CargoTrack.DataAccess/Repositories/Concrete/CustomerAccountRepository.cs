
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Concrete;

public class CustomerAccountRepository : ICustomerAccountRepository
{
    private readonly CargoTrackDbContext _context;

    public CustomerAccountRepository(CargoTrackDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Customers
            .FirstOrDefaultAsync(x =>
                x.Id == id && !x.IsDeleted);
    }

    public void Add(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        _context.Customers.Add(customer);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task<bool> ExecuteInTransactionAsync(
        Func<Task<bool>> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            bool succeeded = await operation();

            if (!succeeded)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
