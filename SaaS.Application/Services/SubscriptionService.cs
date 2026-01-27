using AutoMapper;
using SaaS.Application.DTOs.subscription;
using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;


namespace SaaS.Application.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IRepository<SubscriptionPlan> _plans;
        private readonly IRepository<Subscription> _subscriptions;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SubscriptionService(
            IRepository<SubscriptionPlan> plans,
            IRepository<Subscription> subscriptions,
            IUnitOfWork uow,
            IMapper mapper)
        {
            _plans = plans;
            _subscriptions = subscriptions;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<SubscriptionPlanDto>> GetPlansAsync()
        {
            var plans = await _plans.GetAllAsync();
            return plans.Select(p => _mapper.Map<SubscriptionPlanDto>(p)).ToList();
        }

        public async Task SubscribeAsync(Guid organizationId, CreateSubscriptionDto dto)
        {
            var plan = await _plans.GetByIdAsync(dto.PlanId);
            if (plan == null) throw new ArgumentException("Invalid plan");

            var subscription = new Subscription(organizationId, dto.UserId, plan.Id, plan.DurationInDays);
            await _subscriptions.AddAsync(subscription);
            await _uow.SaveChangesAsync();
        }

        public async Task<SubscriptionPlanDto?> GetCurrentSubscriptionAsync(Guid organizationId, Guid userId)
        {
            var sub = await _subscriptions.GetAsync(s => s.OrganizationId == organizationId && s.UserId == userId && !s.IsExpired());
            if (sub == null) return null;

            var plan = await _plans.GetByIdAsync(sub.PlanId);
            return plan == null ? null : _mapper.Map<SubscriptionPlanDto>(plan);
        }

        public async Task<SaaS.Domain.Entities.Subscription?> GetSubscriptionByIdAsync(Guid id)
        {
            return await _subscriptions.GetByIdAsync(id);
        }
    }
}
