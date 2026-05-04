using InsuranceApp.Application.Common.Models;
using InsuranceApp.Domain.Enums;
using MediatR;

namespace InsuranceApp.Application.Features.Policies.Commands.CreatePolicy;

public record CreatePolicyCommand(
    Guid CustomerId,
    PolicyType Type,
    decimal PremiumAmount,
    decimal CoverageAmount,
    DateOnly StartDate,
    DateOnly EndDate
) : IRequest<Result<Guid>>;
