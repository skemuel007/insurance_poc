using InsuranceApp.Application.Common.Models;
using MediatR;

namespace InsuranceApp.Application.Features.Claims.Commands.SubmitClaim;

public record SubmitClaimCommand(
    Guid PolicyId,
    string Description,
    decimal ClaimedAmount,
    DateOnly IncidentDate
) : IRequest<Result<Guid>>;
