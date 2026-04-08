using portfolio.infrastructure.Data;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Core;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IBaseRepository<ApplicationUser> ApplicationUsers => new BaseRepository<ApplicationUser>(_context);
        public IBaseRepository<Project> Projects => new BaseRepository<Project>(_context);
        public IBaseRepository<Skill> Skills => new BaseRepository<Skill>(_context);
        public IBaseRepository<Experience> Experiences => new BaseRepository<Experience>(_context);
        public IBaseRepository<Education> Educations => new BaseRepository<Education>(_context);
        public IBaseRepository<ContactMessage> Contacts => new BaseRepository<ContactMessage>(_context);

        public IBaseRepository<Profiles> Profiles => new BaseRepository<Profiles>(_context);
        public int Complete() => _context.SaveChanges();

        public void Dispose() => _context.Dispose();
    }
}
