using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using portfolio.infrastructure.Data;
using Portfolio.Application.Interfaces.Services;
using Portfolio.Application.Mappings;
using Portfolio.Application.Services.Email;
using Portfolio.Core;
using Portfolio.WebUI.Helper;

namespace Portfolio.WebUI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddWebServices(this IServiceCollection services, WebApplicationBuilder builder)
        {
            // ==============================================
            // Register DbContext
            // ==============================================
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // ==============================================
            // Identity
            // ==============================================
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedEmail = false;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // ==============================================
            // Cookie
            // ==============================================
            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.Name = "Portfolio.Auth";

                options.ExpireTimeSpan = TimeSpan.FromMinutes(120);
                options.SlidingExpiration = true;

                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            // ==============================================
            // AutoMapper
            // ==============================================
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            // ==============================================
            // File Service
            // ==============================================
            services.AddScoped<IFileServices, FileServices>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            // MVC
            services.AddControllersWithViews();

            return services;
        }
    }
}
