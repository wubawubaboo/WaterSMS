using WaterSMS.Models.DTOs.Inputs;
using WaterSMS.Models.DTOs.Outputs;

namespace WaterSMS.Business.Interfaces;

public interface IUserService
{
    Task<CreatedUserDto> CreateUserAsync(CreateUserDto request);
}