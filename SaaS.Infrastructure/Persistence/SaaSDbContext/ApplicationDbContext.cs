using Microsoft.EntityFrameworkCore;
using SaaS.Application.Interfaces;
using SaaS.Domain.Base;
using SaaS.Domain.Entities;
using System.Linq.Expressions;

namespace SaaS.Infrastructure.Persistence.SaaSDbContext
{
    public class ApplicationDbContext : DbContext
    {
        private readonly Guid _organizationId;

        public Guid CurrentOrganizationId { get; }

        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,ICurrentTenantService tenantService) : base(options)
        {
            _organizationId = tenantService.OrganizationId;
            CurrentOrganizationId = _organizationId;
        }


        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<User> Users => Set<User>();
        public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<EmailLog> EmailLogs => Set<EmailLog>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);


            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(CreateSoftDeleteFilter(entityType.ClrType));
                }


                if (typeof(TenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(CreateTenantFilter(entityType.ClrType));
                }
            }
        }


        private static LambdaExpression CreateSoftDeleteFilter(Type type)
        {
            var param = Expression.Parameter(type, "e");
            var body = Expression.Equal(
            Expression.Property(param, nameof(BaseEntity.IsDeleted)),
            Expression.Constant(false));
            return Expression.Lambda(body, param);
        }


        private LambdaExpression CreateTenantFilter(Type type)
        {
            var param = Expression.Parameter(type, "e");

            // If CurrentOrganizationId is Guid.Empty (no tenant in context), do not apply tenant filtering
            if (CurrentOrganizationId == Guid.Empty)
            {
                return Expression.Lambda(Expression.Constant(true), param);
            }

            // Compare the entity's OrganizationId property to this context's CurrentOrganizationId property
            var left = Expression.Property(param, nameof(TenantEntity.OrganizationId));
            var contextProp = Expression.Property(Expression.Constant(this), nameof(CurrentOrganizationId));
            var body = Expression.Equal(left, contextProp);
            return Expression.Lambda(body, param);
        }
    }
}
