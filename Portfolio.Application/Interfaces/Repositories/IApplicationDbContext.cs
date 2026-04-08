using Microsoft.EntityFrameworkCore;
using Portfolio.Domain.Entities;


namespace Portfolio.Application.Interfaces.Repositories
{
   
    public interface IApplicationDbContext
    {
        DbSet<Project> Projects { get; }
        DbSet<Skill> Skills { get; }
        DbSet<Experience> Experiences { get; }
        DbSet<Education> Educations { get; }
        DbSet<ContactMessage> ContactMessages { get; }
        DbSet<Profiles> Profiles { get; }

        int SaveChanges();
    }

}
