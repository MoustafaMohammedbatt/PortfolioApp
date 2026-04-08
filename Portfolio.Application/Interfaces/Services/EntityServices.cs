using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Application.Services;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces
{
    public class ProfileService : BaseService<Profiles>, IProfileService
    {
        public ProfileService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Profiles) { }
    }


    public class ApplicationUserService : BaseService<ApplicationUser>, IApplicationUserService
    {
        public ApplicationUserService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.ApplicationUsers) { }
    }
    public class SkillService : BaseService<Skill>, ISkillService
    {
        public SkillService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Skills) { }
    }

    public class ProjectService : BaseService<Project>, IProjectService
    {
        public ProjectService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Projects) { }
    }


    public class ExperienceService : BaseService<Experience>, IExperienceService
    {
        public ExperienceService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Experiences) { }
    }

    public class EducationService : BaseService<Education>, IEducationService
    {
        public EducationService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Educations) { }
    }

    public class ContactMessageService : BaseService<ContactMessage>, IContactMessageService
    {
        public ContactMessageService(IUnitOfWork unitOfWork)
            : base(unitOfWork, unitOfWork.Contacts) { }
    }
}
