using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Common.Models;
using InsuranceApp.Domain.Entities;
using MediatR;

namespace InsuranceApp.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateCustomerCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.DateOfBirth,
            request.Address
        );

        context.Customers.Add(customer);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(customer.Id);
    }
}
