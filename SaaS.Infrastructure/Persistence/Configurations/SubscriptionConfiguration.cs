using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS.Domain.Entities;

namespace SaaS.Infrastructure.Persistence.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("Subscriptions");


            builder.HasKey(x => x.Id);


            builder.Property(x => x.Status)
            .HasConversion<int>();


            builder.HasIndex(x => new { x.OrganizationId, x.EndDate });
        }
    }
}
