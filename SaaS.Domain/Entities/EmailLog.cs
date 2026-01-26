using SaaS.Domain.Base;
using SaaS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaaS.Domain.Entities
{
    public class EmailLog : TenantEntity
    {
        public Guid UserId { get; private set; }
        public EmailType Type { get; private set; }
        public DateTime SentAt { get; private set; }


        private EmailLog() { }


        public EmailLog(Guid organizationId, Guid userId, EmailType type)
        {
            OrganizationId = organizationId;
            UserId = userId;
            Type = type;
            SentAt = DateTime.UtcNow;
        }
    }
}
