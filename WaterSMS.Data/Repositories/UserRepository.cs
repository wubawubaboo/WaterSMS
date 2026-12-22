using Microsoft.EntityFrameworkCore;
using WaterSMS.Business.Interfaces;
using WaterSMS.Data.Context;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get user with assigned permissions for authentication
    public async Task<User?> GetByUsernameWithPermissionsAsync(string username)
    {
        return await _context.Users
        .AsNoTracking()
        .Include(u => u.PermissionAssignments)
            .ThenInclude(pa => pa.Permission)
        .FirstOrDefaultAsync(u => u.Username == username);
    }

    // Update password hash
    public async Task UpdatePasswordHashAsync( int userId, string passwordHash)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            throw new KeyNotFoundException(
                $"User with ID {userId} was not found.");
        }

        user.PasswordHash = passwordHash;

        await _context.SaveChangesAsync();
    }

    // Check whether username already exists
    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.Username == username);
    }

    // Check whether department exists
    public async Task<bool> DepartmentExistsAsync(int departmentId)
    {
        return await _context.Departments
            .AnyAsync(d => d.DepartmentId == departmentId);
    }

    // Get permissions using their IDs
    public async Task<List<Permission>> GetPermissionsByIdsAsync(
        List<int> permissionIds)
    {
        return await _context.Permissions
            .Where(p => permissionIds.Contains(p.PermissionId))
            .ToListAsync();
    }

    // Add user without permission assignments
    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    // Create user with assigned permissions
    public async Task<User> CreateAsync(
        User user,
        List<int> permissionIds)
    {
        foreach (var permissionId in permissionIds.Distinct())
        {
            user.PermissionAssignments.Add(new PermissionAssignment
            {
                User = user,
                PermissionId = permissionId,
                ScopeType = "Global",
                ScopeId = null,
                IsActive = true,
                AssignedAt = DateTime.UtcNow
            });
        }

        await _context.Users.AddAsync(user);

        await _context.SaveChangesAsync();

        return user;
    }
}