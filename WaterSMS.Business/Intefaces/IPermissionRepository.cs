using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Interfaces;

public interface IPermissionRepository
{
    Task<List<Permission>> GetAllAsync();

    Task<List<Permission>> GetByUserIdAsync(int userId);

    Task<bool> ExistsAsync(int userId, int permissionId);

    Task AssignAsync(int userId, int permissionId);

    Task RemoveAsync(int userId, int permissionId);
}