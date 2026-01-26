

using Microsoft.AspNetCore.Http;
using SaaS.Application.Interfaces;

namespace SaaS.Infrastructure.Identity
{
    public class CurrentTenantService : ICurrentTenantService
    {
        public Guid OrganizationId { get; }

        public CurrentTenantService(IHttpContextAccessor accessor)
        {
            var claimValue = accessor?.HttpContext?.User?.FindFirst("OrganizationId")?.Value;
            OrganizationId = Guid.TryParse(claimValue, out var g) ? g : Guid.Empty;
        }
    }

}
