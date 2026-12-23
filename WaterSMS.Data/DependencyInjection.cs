using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WaterSMS.Business.Interfaces;
using WaterSMS.Data.Context;
using WaterSMS.Data.Repositories;

namespace WaterSMS.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRpaProcedureRepository, RpaProcedureRepository>();
        services.AddScoped<IRpaRepository, RpaRepository>();
        services.AddScoped<IWorkflowTemplateRepository, WorkflowTemplateRepository>();

        return services;
    }
}
