using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using portfolio.infrastructure.Data;
using Portfolio.Application.Interfaces;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Application.Services;
using Portfolio.Infrastructure.Repositories;
namespace Portfolio.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // ✅ Database Context
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ✅ Unit of Work registration
            services.AddScoped<IUnitOfWork, UnitOfWork>();


            return services;
        }

        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<IExperienceService, ExperienceService>();
            services.AddScoped<IEducationService, EducationService>();
            services.AddScoped<IContactMessageService, ContactMessageService>();

            return services;
        }
    }
}
