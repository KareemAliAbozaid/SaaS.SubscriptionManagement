using SaaS.Domain.Entities;

namespace SaaS.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string Generate(User user);
    }

}
