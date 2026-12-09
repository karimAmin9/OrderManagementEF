namespace OrderManagement.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using OrderManagement.Dtos;
using Mediator;
using OrderManagement.Logic.Contracts.Queries;
using OrderManagement.Logic.Contracts.Commands;

[Route("api/[controller]")]
[ApiController]
[ApiConventionType(typeof(WebApiConventions))]
public class CustomersController(IMediator mediator, ILogger<CustomersController> logger) : ControllerBase
{
  [HttpGet]
  public async Task<IEnumerable<CustomerDto>> GetCustomers(Rating? rating)
  {
    return await mediator.Send(new FindCustomersQuery(rating));
  }

  /// <summary>
  /// Provides detailed data for a customer with the specified ID.
  /// </summary>
  /// <param name="customerId">Unique ID of customer</param>
  [HttpGet("{customerId}")]
  public async Task<ActionResult<CustomerDto>> GetCustomerById([FromRoute] Guid customerId)
  {
        CustomerDto? customer = await mediator.Send(new FindCustomerByIdQuery(customerId));

        if (customer is not null)
        {
            return customer;
        }
        else
        {
            return NotFound(StatusInfo.InvalidCustomerId(customerId));

        }
    }

  [HttpPost]
  public async Task<ActionResult<CustomerDto>> CreateCustomer(CustomerForCreationDto customer)
  {
    var newCustomer = await mediator.Send(new CreateCustomerCommand(customer));
    return CreatedAtAction(actionName: nameof(GetCustomerById), routeValues: new { CustomerId = newCustomer.Id }, value: newCustomer);

    }

  [HttpPut("{customerId}")]
  public Task<ActionResult> UpdateCustomer(Guid customerId, CustomerForUpdateDto customer)
  {
    return Task.FromResult<ActionResult>(new StatusCodeResult(StatusCodes.Status501NotImplemented));
  }

  [HttpDelete("{customerId}")]
  public Task<ActionResult> DeleteCustomer(Guid customerId)
  {
    return Task.FromResult<ActionResult>(new StatusCodeResult(StatusCodes.Status501NotImplemented));
  }
}
