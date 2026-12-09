using Mediator;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Dal;
using OrderManagement.Dtos;
using OrderManagement.Logic.Contracts.Queries;
using OrderManagement.Logic.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Handlers.Queries
{
    internal class FindCustomerByIdHandler(OrderManagementContext db) : IRequestHandler<FindCustomerByIdQuery, CustomerDto?>
    {
        public async ValueTask<CustomerDto?> Handle(FindCustomerByIdQuery query, CancellationToken cancellationToken)
        {
            return await db.Customers
                .Where(c => c.Id == query.CustomerId)
                .ProjectToCustomerDto()
                .SingleOrDefaultAsync(c => c.Id == query.CustomerId);
        }
    }
}
