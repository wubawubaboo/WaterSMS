using WaterSMS.Models.DTOs.Inputs;
using WaterSMS.Models.DTOs.Outputs;

namespace WaterSMS.Business.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request);
}