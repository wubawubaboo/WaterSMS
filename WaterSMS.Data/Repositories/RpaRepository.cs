using Microsoft.EntityFrameworkCore;
using WaterSMS.Data.Context;
using WaterSMS.Models.Entities;
using WaterSMS.Business.Interfaces;

namespace WaterSMS.Data.Repositories;

public class RpaRepository :
    GenericRepository<Rpa>,
    IRpaRepository
{
    public RpaRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Rpa?> GetRpaDetailsAsync(int rpaNumber)
    {
        return await _dbSet
            .Include(r => r.Conductor)
            .Include(r => r.Recipients)
                .ThenInclude(r => r.ZoneMbr)
            .Include(r => r.Recipients)
                .ThenInclude(r => r.Account)
            .Include(r => r.RpaActions)
                .ThenInclude(a => a.User)
            .Include(r => r.RpaSms)
            .FirstOrDefaultAsync(r => r.RpaNumber == rpaNumber);
    }

    public async Task<IEnumerable<Rpa>> GetByStatusAsync(
        string status)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r => r.Status == status)
            .Include(r => r.Conductor)
            .OrderByDescending(r => r.ActivityDateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Rpa>> GetPendingRpasAsync()
    {
        return await GetByStatusAsync("Pending");
    }

    public async Task<IEnumerable<Rpa>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(r => r.Conductor)
            .Include(r => r.Recipients)
                .ThenInclude(r => r.ZoneMbr)
            .Include(r => r.Recipients)
                .ThenInclude(r => r.Account)
            .Include(r => r.RpaActions)
                .ThenInclude(a => a.User)
            .OrderByDescending(r => r.ActivityDateTime)
            .ToListAsync();
    }

    public async Task<bool> UpdateStatusAsync(
        int rpaNumber,
        string status,
        string? remarks = null)
    {
        var rpa = await _dbSet
            .FirstOrDefaultAsync(r => r.RpaNumber == rpaNumber);

        if (rpa == null)
            return false;

        var allowedStatuses = new[]
        {
            "Pending",
            "Completed",
            "Extended",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(status))
            throw new ArgumentException("Invalid RPA status.");

        rpa.Status = status;

        if (remarks != null)
            rpa.Remarks = remarks;

        await _context.SaveChangesAsync();

        return true;
    }
}