
using Microsoft.AspNetCore.Identity;
using WaterSMS.Business.Interfaces;
using WaterSMS.Models.DTOs.Inputs;
using WaterSMS.Models.DTOs.Outputs;
using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request)
    {
        var user = await _userRepository
            .GetByUsernameWithPermissionsAsync(request.Username);

        if (user == null || !user.IsActive)
            return null;

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            return null;

        var verificationResult =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

        if (verificationResult ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (verificationResult ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    request.Password);

            await _userRepository.UpdatePasswordHashAsync(
                user.UserId,
                user.PasswordHash);
        }

        var now = DateTime.UtcNow;

        var permissions = user.PermissionAssignments
            .Where(pa =>
                pa.IsActive &&
                (pa.EffectiveFrom == null || pa.EffectiveFrom <= now) &&
                (pa.EffectiveTo == null || pa.EffectiveTo > now))
            .Select(pa => pa.Permission.PermissionName)
            .Distinct()
            .ToList();

        var tokenResult = _tokenService.GenerateToken(
            user.UserId,
            user.Username,
            user.Fullname,
            permissions);

        return new LoginResponseDto
        {
            AccessToken = tokenResult.Token,
            ExpiresAt = tokenResult.ExpiresAt,

            User = new AuthUserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Fullname = user.Fullname,
                Permissions = permissions
            }
        };
    }
}
