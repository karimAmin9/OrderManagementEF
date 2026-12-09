using OrderManagement.Domain;
using OrderManagement.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Contracts.Queries
{
    public record FindCustomersQuery(Dtos.Rating? Rating = null) : IQuery<IEnumerable<CustomerDto>>
    {
    }
}
