using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuranceApp.Infrastructure.Persistence.Configurations;

public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PolicyNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(p => p.PolicyNumber).IsUnique();
        builder.Property(p => p.Type).HasConversion<string>().IsRequired();
        builder.Property(p => p.Status).HasConversion<string>().IsRequired();
        builder.Property(p => p.PremiumAmount).HasPrecision(18, 2);
        builder.Property(p => p.CoverageAmount).HasPrecision(18, 2);
        builder.HasMany(p => p.Claims).WithOne(c => c.Policy).HasForeignKey(c => c.PolicyId).OnDelete(DeleteBehavior.Restrict);
    }
}
