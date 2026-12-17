using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Interfaces;

public interface IUserRepository
{
    // Authentication
    Task<User?> GetByUsernameWithPermissionsAsync(string username);

    // User management
    Task AddAsync(User user);

    Task UpdatePasswordHashAsync(int userId, string passwordHash);

    Task<bool> UsernameExistsAsync(string username);

    Task<bool> DepartmentExistsAsync(int departmentId);

    Task<List<Permission>> GetPermissionsByIdsAsync(
        List<int> permissionIds);

    Task<User> CreateAsync(
        User user,
        List<int> permissionIds);
}