using SaaS.Application.DTOs.subscription;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SaaS.Application.Interfaces
{
    public interface ISubscriptionService
    {
        Task<IReadOnlyList<SubscriptionPlanDto>> GetPlansAsync();
        Task SubscribeAsync(Guid organizationId, CreateSubscriptionDto dto);
        Task<SubscriptionPlanDto?> GetCurrentSubscriptionAsync(Guid organizationId, Guid userId);
        Task<SaaS.Domain.Entities.Subscription?> GetSubscriptionByIdAsync(Guid id);
    }
}
