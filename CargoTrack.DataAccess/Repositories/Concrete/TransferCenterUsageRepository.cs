
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Concrete;

public class TransferCenterUsageRepository
    : ITransferCenterUsageRepository
{
    private readonly CargoTrackDbContext _context;

    public TransferCenterUsageRepository(
        CargoTrackDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasMovementsAsync(Guid transferCenterId)
    {
        return await _context.CargoMovements
            .AsNoTracking()
            .AnyAsync(x =>
                x.TransferCenterId == transferCenterId);
    }
}
