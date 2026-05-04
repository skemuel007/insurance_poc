using InsuranceApp.Application.Common.Models;
using MediatR;

namespace InsuranceApp.Application.Features.Customers.Queries.GetCustomers;

public record GetCustomersQuery(int Page = 1, int PageSize = 10) : IRequest<PagedResult<CustomerDto>>;

public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateOnly DateOfBirth,
    string Address,
    DateTime CreatedAt
);
