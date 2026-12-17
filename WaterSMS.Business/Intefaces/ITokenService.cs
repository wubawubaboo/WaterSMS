
namespace WaterSMS.Business.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        int userId,
        string username,
        string fullname,
        IEnumerable<string> permissions);
}
