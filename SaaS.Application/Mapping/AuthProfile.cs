using AutoMapper;
using SaaS.Application.DTOs.auth;
using SaaS.Domain.Entities;

namespace SaaS.Application.Mapping
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<User, AuthResultDto>();

            CreateMap<RegisterDto, User>()
                .ForMember(x => x.PasswordHash, opt => opt.Ignore())
                .ForMember(x => x.Role, opt => opt.Ignore())
                .ForMember(x => x.OrganizationId, opt => opt.Ignore());
        }
    }

}
