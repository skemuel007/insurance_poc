using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Common.Models;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Application.Features.Policies.Commands.CreatePolicy;

public class CreatePolicyCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePolicyCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        var customerExists = await context.Customers.AnyAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (!customerExists)
            throw new NotFoundException(nameof(Customer), request.CustomerId);

        var policy = Policy.Create(
            request.CustomerId,
            request.Type,
            request.PremiumAmount,
            request.CoverageAmount,
            request.StartDate,
            request.EndDate
        );

        context.Policies.Add(policy);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(policy.Id);
    }
}
