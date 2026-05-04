using InsuranceApp.Application.Common.Models;
using MediatR;

namespace InsuranceApp.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateOnly DateOfBirth,
    string Address
) : IRequest<Result<Guid>>;
