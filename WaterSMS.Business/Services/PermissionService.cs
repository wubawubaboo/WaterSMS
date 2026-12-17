using WaterSMS.Business.Interfaces;
using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Services;

public class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;

    public PermissionService(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public async Task<List<Permission>> GetAllPermissionsAsync()
    {
        return await _permissionRepository.GetAllAsync();
    }

    public async Task<List<Permission>> GetUserPermissionsAsync(int userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("Invalid user ID.", nameof(userId));
        }

        return await _permissionRepository.GetByUserIdAsync(userId);
    }

    public async Task AssignPermissionAsync(int userId, int permissionId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("Invalid user ID.", nameof(userId));
        }

        if (permissionId <= 0)
        {
            throw new ArgumentException(
                "Invalid permission ID.",
                nameof(permissionId));
        }

        var alreadyAssigned =
            await _permissionRepository.ExistsAsync(userId, permissionId);

        if (alreadyAssigned)
        {
            throw new InvalidOperationException(
                "This permission is already assigned to the user.");
        }

        await _permissionRepository.AssignAsync(userId, permissionId);
    }

    public async Task RemovePermissionAsync(int userId, int permissionId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("Invalid user ID.", nameof(userId));
        }

        if (permissionId <= 0)
        {
            throw new ArgumentException(
                "Invalid permission ID.",
                nameof(permissionId));
        }

        var exists =
            await _permissionRepository.ExistsAsync(userId, permissionId);

        if (!exists)
        {
            throw new KeyNotFoundException(
                "The user does not have this permission.");
        }

        await _permissionRepository.RemoveAsync(userId, permissionId);
    }
}