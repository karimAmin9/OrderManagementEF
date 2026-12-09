using OrderManagement.Domain;
using OrderManagement.Dtos;
using Riok.Mapperly.Abstractions;

namespace OrderManagement.Logic.Mappers;

[Mapper]
internal static partial class CustomerMapper
{

  [MapperIgnoreSource(nameof(Customer.Orders))]
  public static partial CustomerDto ToCustomerDto(this Customer customer);
  
  public static partial IEnumerable<CustomerDto> ToCustomerDtoEnumeration(this IEnumerable<Customer> customers);

  public static partial IQueryable<CustomerDto> ProjectToCustomerDto(this IQueryable<Customer> query);

  [MapperIgnoreTarget(nameof(Customer.Id))]
  [MapperIgnoreTarget(nameof(Customer.TotalRevenue))]
  [MapperIgnoreTarget(nameof(Customer.Orders))]
  public static partial Customer ToCustomer(this CustomerForCreationDto customer);

  [MapperIgnoreSource(nameof(Customer.Id))]
  [MapperIgnoreSource(nameof(Customer.TotalRevenue))]
  [MapperIgnoreSource(nameof(Customer.Address))]
  [MapperIgnoreSource(nameof(Customer.Orders))]
  public static partial CustomerForUpdateDto ToCustomerForUpdateDto(this Customer customer);

  [MapperIgnoreTarget(nameof(Customer.Id))]
  [MapperIgnoreTarget(nameof(Customer.TotalRevenue))]
  [MapperIgnoreTarget(nameof(Customer.Orders))]
  [MapperIgnoreTarget(nameof(Customer.Address))]
  public static partial void UpdateCustomer(this CustomerForUpdateDto customerForUpdateDto, Customer customer);
}
