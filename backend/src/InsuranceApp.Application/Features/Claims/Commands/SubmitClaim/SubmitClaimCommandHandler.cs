using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Common.Models;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Application.Features.Claims.Commands.SubmitClaim;

public class SubmitClaimCommandHandler(IApplicationDbContext context)
    : IRequestHandler<SubmitClaimCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(SubmitClaimCommand request, CancellationToken cancellationToken)
    {
        var policy = await context.Policies.FirstOrDefaultAsync(p => p.Id == request.PolicyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Policy), request.PolicyId);

        var claim = Claim.Create(policy.Id, request.Description, request.ClaimedAmount, request.IncidentDate);

        context.Claims.Add(claim);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(claim.Id);
    }
}
