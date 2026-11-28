using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Concrete;

public class CargoRepository : GenericRepository<Cargo>, ICargoRepository
{
    private readonly CargoTrackDbContext _context;

    public CargoRepository(CargoTrackDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<List<Cargo>> GetAllWithDetailsAsync()
    {
        return await _context.Set<Cargo>()
            .Where(x => !x.IsDeleted)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.DestinationBranch)
            .Include(x => x.OriginBranch)
            .ToListAsync();
    }

    public async Task<Cargo?> GetByIdWithDetailsAsync(Guid cargoId)
    {
        return await _context.Set<Cargo>()
            .Where(x => !x.IsDeleted)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .Include(x => x.DeliveryAddress)
            .Include(x => x.CargoMovements)
            .Include(x => x.Delivery)
            .Include(x => x.DeliveryExceptions)
            .FirstOrDefaultAsync(x => x.Id == cargoId);
    }


    public async Task<Cargo?> GetByTrackingNumberAsync(string trackingNumber)
    {
        return await _context.Set<Cargo>()
            .AsNoTracking()
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .Include(x => x.CargoMovements)
            .FirstOrDefaultAsync(x =>
                !x.IsDeleted &&
                x.TrackingNumber == trackingNumber);
    }

    public async Task<List<Cargo>> GetByCustomerIdWithDetailsAsync(
        Guid customerId)
    {
        return await _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.SenderId == customerId ||
                 x.ReceiverId == customerId))
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<Cargo>> GetByBranchIdWithDetailsAsync(
        Guid branchId)
    {
        return await _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.OriginBranchId == branchId ||
                 x.DestinationBranchId == branchId))
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }


    public async Task<(List<Cargo> Items, int TotalCount)>
        GetCustomerPageAsync(Guid customerId, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.SenderId == customerId ||
                 x.ReceiverId == customerId));

        int totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(List<Cargo> Items, int TotalCount)>
        GetBranchPageAsync(Guid branchId, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.OriginBranchId == branchId ||
                 x.DestinationBranchId == branchId));

        int totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .ToListAsync();

        return (items, totalCount);
    }


    public async Task<(List<Cargo> Items, int TotalCount)>
        SearchCustomerPageAsync(
            Guid customerId,
            string? search,
            string? category,
            int page,
            int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.SenderId == customerId ||
                 x.ReceiverId == customerId));

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();

            query = query.Where(x =>
                x.TrackingNumber.Contains(term) ||
                x.OriginBranch.BranchName.Contains(term) ||
                x.DestinationBranch.BranchName.Contains(term));
        }

        query = category switch
        {
            "active" => query.Where(x =>
                x.Status != CargoStatus.Delivered &&
                x.Status != CargoStatus.ReturnedToSender),

            "delivered" => query.Where(x =>
                x.Status == CargoStatus.Delivered),

            "returned" => query.Where(x =>
                x.Status == CargoStatus.ReturnedToSender),

            _ => query
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(int Total, int Active, int Delivered, int Returned)>
        GetCustomerStatsAsync(Guid customerId)
    {
        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                (x.SenderId == customerId ||
                 x.ReceiverId == customerId));

        int total = await query.CountAsync();

        int delivered = await query.CountAsync(x =>
            x.Status == CargoStatus.Delivered);

        int returned = await query.CountAsync(x =>
            x.Status == CargoStatus.ReturnedToSender);

        int active = total - delivered - returned;

        return (total, active, delivered, returned);
    }


    public async Task<(List<Cargo> Items, int TotalCount)>
        SearchBranchPageAsync(
            Guid branchId,
            string? search,
            int? status,
            string? type,
            int page,
            int pageSize)
    {
        if (branchId == Guid.Empty)
            return (new List<Cargo>(), 0);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                (x.OriginBranchId == branchId ||
                 x.DestinationBranchId == branchId));

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();

            query = query.Where(x =>
                x.TrackingNumber.Contains(term) ||
                x.OriginBranch.BranchName.Contains(term) ||
                x.DestinationBranch.BranchName.Contains(term));
        }

        if (status.HasValue &&
            Enum.IsDefined(typeof(CargoStatus), status.Value))
        {
            var cargoStatus = (CargoStatus)status.Value;
            query = query.Where(x => x.Status == cargoStatus);
        }

        if (type == "Standard")
        {
            query = query.Where(x => x.Type == DeliveryType.Standard);
        }
        else if (type == "Urgent")
        {
            query = query.Where(x => x.Type == DeliveryType.Urgent);
        }

        int totalCount = await query.CountAsync();

        // Sayfalama veritabanında uygulanır.
        var items = await query
            .OrderByDescending(x => x.CreatedDate)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.OriginBranch)
            .Include(x => x.DestinationBranch)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(int Total, int Active, int Delivered, int Problems)>
        GetBranchStatsAsync(Guid branchId)
    {
        if (branchId == Guid.Empty)
            return (0, 0, 0, 0);

        var query = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                (x.OriginBranchId == branchId ||
                 x.DestinationBranchId == branchId));

        int total = await query.CountAsync();

        int delivered = await query.CountAsync(x =>
            x.Status == CargoStatus.Delivered);

        int returned = await query.CountAsync(x =>
            x.Status == CargoStatus.ReturnedToSender);

        int problems = await query.CountAsync(x =>
            x.Status == CargoStatus.DeliveryFailed ||
            x.Status == CargoStatus.ReturnInProgress);

        int active = total - delivered - returned;

        return (total, active, delivered, problems);
    }

}
