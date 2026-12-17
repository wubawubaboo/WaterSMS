using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Interfaces;

public interface IPermissionService
{
    Task<List<Permission>> GetAllPermissionsAsync();

    Task<List<Permission>> GetUserPermissionsAsync(int userId);

    Task AssignPermissionAsync(int userId, int permissionId);

    Task RemovePermissionAsync(int userId, int permissionId);
}