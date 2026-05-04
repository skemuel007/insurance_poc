using InsuranceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Policy> Policies { get; }
    DbSet<Claim> Claims { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
