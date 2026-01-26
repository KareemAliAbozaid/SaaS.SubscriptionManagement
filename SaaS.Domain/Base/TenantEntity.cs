

namespace SaaS.Domain.Base
{
    public abstract class TenantEntity : BaseEntity
    {
        public Guid OrganizationId { get; protected set; }
    }
}
