using Microsoft.AspNetCore.Identity;
using WaterSMS.Business.Interfaces;
using WaterSMS.Models.DTOs.Inputs;
using WaterSMS.Models.DTOs.Outputs;
using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<CreatedUserDto> CreateUserAsync(
        CreateUserDto request)
    {
        var username = request.Username.Trim();

        if (await _userRepository.UsernameExistsAsync(username))
        {
            throw new InvalidOperationException(
                "Username is already taken.");
        }

        if (!await _userRepository.DepartmentExistsAsync(
            request.DepartmentId))
        {
            throw new KeyNotFoundException(
                "Department does not exist.");
        }

        var permissionIds = request.PermissionIds
            .Distinct()
            .ToList();

        var permissions =
            await _userRepository.GetPermissionsByIdsAsync(
                permissionIds);

        if (permissions.Count != permissionIds.Count)
        {
            throw new ArgumentException(
                "One or more permission IDs are invalid.");
        }

        var user = new User
        {
            Fullname = request.Fullname.Trim(),
            Username = username,
            DepartmentId = request.DepartmentId,
            Position = request.Position.Trim(),
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        var createdUser = await _userRepository.CreateAsync(
            user,
            permissionIds);

        return new CreatedUserDto
        {
            UserId = createdUser.UserId,
            Fullname = createdUser.Fullname,
            Username = createdUser.Username,
            DepartmentId = createdUser.DepartmentId,
            Position = createdUser.Position,
            IsActive = createdUser.IsActive,
            Permissions = permissions
                .Select(p => p.PermissionName)
                .ToList()
        };
    }
}