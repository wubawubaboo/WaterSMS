using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Interfaces;

public interface IRpaRepository : IGenericRepository<Rpa>
{
    Task<Rpa?> GetRpaDetailsAsync(int rpaNumber);

    Task<IEnumerable<Rpa>> GetByStatusAsync(string status);

    Task<IEnumerable<Rpa>> GetPendingRpasAsync();

    Task<IEnumerable<Rpa>> GetAllWithDetailsAsync();

    Task<bool> UpdateStatusAsync(
        int rpaNumber,
        string status,
        string? remarks = null);
}