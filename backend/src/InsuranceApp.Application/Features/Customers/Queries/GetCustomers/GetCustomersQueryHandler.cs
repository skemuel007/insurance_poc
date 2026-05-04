using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Application.Features.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    public async Task<PagedResult<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = context.Customers.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CustomerDto(c.Id, c.FirstName, c.LastName, c.Email, c.Phone, c.DateOfBirth, c.Address, c.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
