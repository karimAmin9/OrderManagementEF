using Mediator;
using OrderManagement.Dal;
using OrderManagement.Dtos;
using OrderManagement.Logic.Contracts.Commands;
using OrderManagement.Logic.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Handlers.Commands
{
    internal class CreateCustomerHandler(OrderManagementContext db): IRequestHandler<CreateCustomerCommand, CustomerDto>
    {
        public async ValueTask<CustomerDto> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
        {
            Domain.Customer customer = command.Customer.ToCustomer();
            await db.Customers.AddAsync(customer, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            return customer.ToCustomerDto();
        }
    }
}
