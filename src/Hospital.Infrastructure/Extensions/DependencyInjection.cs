using Hospital.Application.Appointments.Interfaces;
using Hospital.Infrastructure.Persistence;
using Hospital.Infrastructure.Repositories.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<HospitalDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        return services;
    }
}
