using AutoMapper;
using Portfolio.Application.DTOs;


namespace Portfolio.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            // ===== Skill =====
            CreateMap<Skill, SkillDto>().ReverseMap();
            CreateMap<SkillDto, Skill>();

            // ===== Experience =====
            CreateMap<Experience, ExperienceDto>().ReverseMap();
            CreateMap<ExperienceDto, Experience>();

            // ===== Education =====
            CreateMap<Education, EducationDto>().ReverseMap();
            CreateMap<EducationDto, Education>();

            // ===== ContactMessage =====
            CreateMap<ContactMessage, ContactMessageDto>().ReverseMap();
            CreateMap<ContactMessageDto, ContactMessage>();

            // ===== Project =====
            CreateMap<Project, ProjectDto>().ReverseMap();
            CreateMap<ProjectDto, Project>();
        }
    }
}