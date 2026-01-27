using SaaS.Application.DTOs.subscription;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SaaS.Application.Interfaces
{
    public interface IPlanService
    {
        Task<IReadOnlyList<SubscriptionPlanDto>> GetAllAsync();
        Task<SubscriptionPlanDto> GetByIdAsync(Guid id);
        Task<SubscriptionPlanDto> CreateAsync(CreatePlanDto dto);
        Task DeleteAsync(Guid id);
    }
}
