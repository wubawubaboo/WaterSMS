using Microsoft.EntityFrameworkCore;
using WaterSMS.Business.Interfaces;
using WaterSMS.Data.Context;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly AppDbContext _context;

    public PermissionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Permission>> GetAllAsync()
    {
        return _context.Permissions
            .AsNoTracking()
            .OrderBy(p => p.PermissionName)
            .ToListAsync();
    }

    public Task<List<Permission>> GetByUserIdAsync(int userId)
    {
        return _context.PermissionAssignments
            .AsNoTracking()
            .Where(pm => pm.UserId == userId)
            .Select(pm => pm.Permission)
            .OrderBy(p => p.PermissionName)
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(int userId, int permissionId)
    {
        return _context.PermissionAssignments
            .AsNoTracking()
            .AnyAsync(pm =>
                pm.UserId == userId &&
                pm.PermissionId == permissionId);
    }

    public async Task AssignAsync(int userId, int permissionId)
    {
        var assignment = new PermissionAssignment
        {
            UserId = userId,
            PermissionId = permissionId,
            ScopeType = "Global",
            ScopeId = null,
            IsActive = true,
            EffectiveFrom = DateTime.UtcNow,
            EffectiveTo = null,
            AssignedAt = DateTime.UtcNow
        };

        _context.PermissionAssignments.Add(assignment);

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int userId, int permissionId)
    {
        var permissionMap = await _context.PermissionAssignments
            .FirstOrDefaultAsync(pm =>
                pm.UserId == userId &&
                pm.PermissionId == permissionId);

        if (permissionMap == null)
        {
            throw new KeyNotFoundException(
                "The user does not have this permission.");
        }

        _context.PermissionAssignments.Remove(permissionMap);
        await _context.SaveChangesAsync();
    }
}