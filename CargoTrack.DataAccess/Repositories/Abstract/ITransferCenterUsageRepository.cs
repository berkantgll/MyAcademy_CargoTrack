
namespace CargoTrack.DataAccess.Repositories.Abstract;

public interface ITransferCenterUsageRepository
{
    Task<bool> HasMovementsAsync(Guid transferCenterId);
}
