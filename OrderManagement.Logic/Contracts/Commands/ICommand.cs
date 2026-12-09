using Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Contracts.Commands
{
    internal interface ICommand<out TStatus> : IRequest<TStatus>
    {
    }
}
