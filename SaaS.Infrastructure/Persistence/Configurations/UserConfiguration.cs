using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS.Domain.Entities;

namespace SaaS.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");


            builder.HasKey(x => x.Id);
            builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);


            builder.HasIndex(x => new { x.Email, x.OrganizationId })
            .IsUnique();
        }
    }
}
