using OrderManagement.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Contracts.Queries
{
    public record FindCustomerByIdQuery(Guid CustomerId) : IQuery<CustomerDto?>
    {
    }
}
