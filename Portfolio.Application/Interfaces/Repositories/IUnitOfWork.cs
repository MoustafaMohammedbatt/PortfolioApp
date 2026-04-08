using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<ApplicationUser> ApplicationUsers { get; }
        IBaseRepository<Project> Projects { get; }
        IBaseRepository<Skill> Skills { get; }
        IBaseRepository<Experience> Experiences { get; }
        IBaseRepository<Education> Educations { get; }
        IBaseRepository<ContactMessage> Contacts { get; }
        IBaseRepository<Profiles> Profiles { get; }

        int Complete();
    }
}
