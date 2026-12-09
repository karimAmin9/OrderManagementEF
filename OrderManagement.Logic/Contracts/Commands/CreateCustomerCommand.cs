using OrderManagement.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Contracts.Commands
{
    public record CreateCustomerCommand(CustomerForCreationDto Customer) : ICommand<CustomerDto>
    {
    }
}
