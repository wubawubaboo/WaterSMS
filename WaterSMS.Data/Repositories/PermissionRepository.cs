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
        return _context.PermissionMaps
            .AsNoTracking()
            .Where(pm => pm.UserId == userId)
            .Select(pm => pm.Permission)
            .OrderBy(p => p.PermissionName)
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(int userId, int permissionId)
    {
        return _context.PermissionMaps
            .AsNoTracking()
            .AnyAsync(pm =>
                pm.UserId == userId &&
                pm.PermissionId == permissionId);
    }

    public async Task AssignAsync(int userId, int permissionId)
    {
        _context.PermissionMaps.Add(new PermissionMap
        {
            UserId = userId,
            PermissionId = permissionId
        });

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int userId, int permissionId)
    {
        var permissionMap = await _context.PermissionMaps
            .FirstOrDefaultAsync(pm =>
                pm.UserId == userId &&
                pm.PermissionId == permissionId);

        if (permissionMap == null)
        {
            throw new KeyNotFoundException(
                "The user does not have this permission.");
        }

        _context.PermissionMaps.Remove(permissionMap);
        await _context.SaveChangesAsync();
    }
}