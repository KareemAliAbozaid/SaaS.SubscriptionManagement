using System;

namespace SaaS.Application.DTOs.subscription
{
    public class CreateSubscriptionDto
    {
        public Guid PlanId { get; set; }
        public Guid UserId { get; set; }
    }
}
