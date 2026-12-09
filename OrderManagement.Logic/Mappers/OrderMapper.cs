using OrderManagement.Domain;
using OrderManagement.Dtos;
using Riok.Mapperly.Abstractions;

namespace OrderManagement.Logic.Mappers;

[Mapper]
internal static partial class OrderMapper
{
  public static partial OrderDto ToOrderDto(this Order order);
  
  public static partial IEnumerable<OrderDto> ToOrderDtoEnumeration(this IEnumerable<Order> orders);

  public static partial IQueryable<OrderDto> ProjectToOrderDto(this IQueryable<Order> query);

  [MapperIgnoreTarget(nameof(Order.Id))]
  [MapperIgnoreTarget(nameof(Order.Customer))]
  public static partial Order ToOrder(this OrderForCreationDto orderForCreationDto);

  [MapperIgnoreTarget(nameof(Order.Id))]
  [MapperIgnoreTarget(nameof(Order.Customer))]
  public static partial void UpdateOrder(this OrderForUpdateDto orderForUpdateDto, Order order);
}
