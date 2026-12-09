using Riok.Mapperly.Abstractions;

namespace OrderManagement.Logic.Mappers;

[Mapper]
internal static partial class RatingMapper
{
  public static partial Domain.Rating? ToRating(this Dtos.Rating? rating);

}
