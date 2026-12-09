using Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Logic.Contracts.Queries
{
    internal interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
}
