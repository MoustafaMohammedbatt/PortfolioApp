using AutoMapper;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Core;
using Portfolio.Domain.Entities;
using System.Reflection;

namespace portfolio.infrastructure.Data
{
	public class ApplicationDbContext:  IdentityDbContext<ApplicationUser> , IApplicationDbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        public DbSet<Profiles> Profiles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

       

			base.OnModelCreating(modelBuilder);

        }
    }
}
