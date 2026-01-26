

namespace SaaS.Application.Interfaces
{
    public interface ICurrentTenantService
    {
        Guid OrganizationId { get; }
    }
}
