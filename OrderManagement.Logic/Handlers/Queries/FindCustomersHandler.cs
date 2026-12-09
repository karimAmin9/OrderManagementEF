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
    internal class FindCustomersHandler(OrderManagementContext db) : IRequestHandler<FindCustomersQuery, IEnumerable<CustomerDto>>
    {
        public async ValueTask<IEnumerable<CustomerDto>> Handle(FindCustomersQuery query, CancellationToken cancellationToken)
        {
            var customerQuery = db.Customers.Include(c => c.Address);

            if (query.Rating is null)
            {
                return await customerQuery.ProjectToCustomerDto().ToListAsync(cancellationToken);
               
            } 
            else
            {
                return await customerQuery.Where(c => c.Rating == query.Rating.ToRating()).ProjectToCustomerDto().ToListAsync(cancellationToken);
               
            }
        }
    }
}
