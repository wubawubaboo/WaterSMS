using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WaterSMS.Data.Context;
using WaterSMS.Business.Interfaces;
using WaterSMS.Business.DTOs.StoredProcedures;
using WaterSMS.Business.DTOs.Inputs;
namespace WaterSMS.Data.Repositories;

public class RpaProcedureRepository : IRpaProcedureRepository
{
    private readonly AppDbContext _context;

    public RpaProcedureRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task ReviewAsync(int rpaNumber, int userId)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $@"EXEC dbo.sp_RPA_Review
                @RpaNumber = {rpaNumber},
                @UserId = {userId}"
        );
    }

    public async Task ApproveAsync(
        int rpaNumber,
        int userId,
        string? remarks)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $@"EXEC dbo.sp_RPA_Approve
                @RpaNumber = {rpaNumber},
                @UserId = {userId},
                @Remarks = {remarks}"
        );
    }

    public async Task CancelAsync(int rpaNumber, int userId, string? remarks)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $@"EXEC dbo.sp_RPA_Cancel
                @RpaNumber = {rpaNumber},
                @UserId = {userId},
                @Remarks = {remarks}"
        );
    }

    // ==========================================
    // BATCH RECIPIENT INSERTION
    // ==========================================

    public async Task AddMultipleRecipientsAsync(
        int rpaNumber,
        IEnumerable<RpaRecipientInputDto> recipients)
    {
        var table = new DataTable();

        table.Columns.Add("zone_mbr_id", typeof(int));
        table.Columns.Add("account_id", typeof(int));

        foreach (var recipient in recipients)
        {
            table.Rows.Add(
                recipient.ZoneMbrId.HasValue
                    ? recipient.ZoneMbrId.Value
                    : DBNull.Value,

                recipient.AccountId.HasValue
                    ? recipient.AccountId.Value
                    : DBNull.Value
            );
        }

        var rpaParameter = new SqlParameter(
            "@RpaNumber",
            SqlDbType.Int)
        {
            Value = rpaNumber
        };

        var recipientsParameter = new SqlParameter(
            "@Recipients",
            SqlDbType.Structured)
        {
            TypeName = "dbo.RecipientTargetType",
            Value = table
        };

        await _context.Database.ExecuteSqlRawAsync(
            @"EXEC dbo.sp_RPARecipient_AddMultiple
                @RpaNumber = @RpaNumber,
                @Recipients = @Recipients",
            rpaParameter,
            recipientsParameter
        );
    }

    // ==========================================
    // SMS ATTEMPT
    // ==========================================

    public async Task<int> AddSmsAttemptAsync(
        int rpaNumber,
        string phoneNumber,
        int attemptNumber,
        string status,
        string? errorMessage = null)
    {
        var rpaParameter = new SqlParameter(
            "@RpaNumber",
            SqlDbType.Int)
        {
            Value = rpaNumber
        };

        var phoneParameter = new SqlParameter(
            "@PhoneNumber",
            SqlDbType.VarChar,
            20)
        {
            Value = phoneNumber
        };

        var attemptNumberParameter = new SqlParameter(
            "@AttemptNumber",
            SqlDbType.Int)
        {
            Value = attemptNumber
        };

        var statusParameter = new SqlParameter(
            "@Status",
            SqlDbType.VarChar,
            30)
        {
            Value = status
        };

        var errorMessageParameter = new SqlParameter(
            "@ErrorMessage",
            SqlDbType.VarChar,
            -1)
        {
            Value = (object?)errorMessage ?? DBNull.Value
        };

        return await _context.Database.SqlQueryRaw<int>(
            @"EXEC dbo.sp_RPASMS_AddAttempt
                @RpaNumber = @RpaNumber,
                @PhoneNumber = @PhoneNumber,
                @AttemptNumber = @AttemptNumber,
                @Status = @Status,
                @ErrorMessage = @ErrorMessage",
            rpaParameter,
            phoneParameter,
            attemptNumberParameter,
            statusParameter,
            errorMessageParameter
        ).SingleAsync();
    }

    // ==========================================
    // DASHBOARD
    // ==========================================

    public async Task<List<RpaStatusCountDto>>
        GetRpaStatusCountsAsync()
    {
        return await _context.RpaStatusCounts
            .FromSqlRaw(
                "EXEC dbo.sp_Dashboard_GetRPAStatusCounts")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<MonthlyRpaStatsDto>>
        GetMonthlyRpaStatsAsync(int year)
    {
        return await _context.MonthlyRpaStats
            .FromSqlInterpolated(
                $"EXEC dbo.sp_Dashboard_GetMonthlyRPAStats @Year = {year}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<RecentRpaDto>>
        GetRecentRpasAsync(int top = 10)
    {
        return await _context.RecentRpas
            .FromSqlInterpolated(
                $"EXEC dbo.sp_Dashboard_GetRecentRPAs @Top = {top}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<PendingRpaDto>>
        GetPendingRpasAsync(int top = 10)
    {
        return await _context.PendingRpas
            .FromSqlInterpolated(
                $"EXEC dbo.sp_Dashboard_GetPendingRPAs @Top = {top}")
            .AsNoTracking()
            .ToListAsync();
    }

    // ==========================================
    // REPORTS
    // ==========================================

    public async Task<List<RpaByDateRangeDto>>
        GetRpaByDateRangeAsync(
            DateTime startDate,
            DateTime endDate)
    {
        return await _context.RpaDateReports
            .FromSqlInterpolated(
                $@"EXEC dbo.sp_Report_RPAByDateRange
                    @StartDate = {startDate},
                    @EndDate = {endDate}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<RpaByDepartmentDto>>
        GetRpaByDepartmentAsync(
            DateTime startDate,
            DateTime endDate)
    {
        return await _context.RpaDepartmentReports
            .FromSqlInterpolated(
                $@"EXEC dbo.sp_Report_RPAByDepartment
                    @StartDate = {startDate},
                    @EndDate = {endDate}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<RpaActionHistoryDto>>
        GetRpaActionHistoryAsync(int rpaNumber)
    {
        return await _context.RpaActionHistories
            .FromSqlInterpolated(
                $"EXEC dbo.sp_Report_RPAActionHistory @RpaNumber = {rpaNumber}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<SmsDeliveryStatusDto>>
        GetSmsDeliveryStatusAsync(
            DateTime startDate,
            DateTime endDate)
    {
        return await _context.SmsDeliveryReports
            .FromSqlInterpolated(
                $@"EXEC dbo.sp_Report_SMSDeliveryStatus
                    @StartDate = {startDate},
                    @EndDate = {endDate}")
            .AsNoTracking()
            .ToListAsync();
    }
}