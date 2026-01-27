using AutoMapper;
using SaaS.Application.DTOs.subscription;
using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SaaS.Application.Services
{
    public class PlanService : IPlanService
    {
        private readonly IRepository<SubscriptionPlan> _plans;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public PlanService(IRepository<SubscriptionPlan> plans, IUnitOfWork uow, IMapper mapper)
        {
            _plans = plans;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<SubscriptionPlanDto>> GetAllAsync()
        {
            var plans = await _plans.GetAllAsync();
            return plans.Select(p => _mapper.Map<SubscriptionPlanDto>(p)).ToList();
        }

        public async Task<SubscriptionPlanDto> GetByIdAsync(Guid id)
        {
            var plan = await _plans.GetByIdAsync(id);
            if (plan == null) throw new KeyNotFoundException("Plan not found");
            return _mapper.Map<SubscriptionPlanDto>(plan);
        }

        public async Task<SubscriptionPlanDto> CreateAsync(CreatePlanDto dto)
        {
            var plan = new SubscriptionPlan(dto.Name, dto.Price, dto.DurationInDays, dto.StripePriceId);
            await _plans.AddAsync(plan);
            await _uow.SaveChangesAsync();
            return _mapper.Map<SubscriptionPlanDto>(plan);
        }

        public async Task DeleteAsync(Guid id)
        {
            var plan = await _plans.GetByIdAsync(id);
            if (plan == null) throw new KeyNotFoundException("Plan not found");
            _plans.Delete(plan);
            await _uow.SaveChangesAsync();
        }
    }
}
