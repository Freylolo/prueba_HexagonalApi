using PruebaHexagonal.Api.Domain.Entities;
using PruebaHexagonal.WebApi.DTOs;

namespace PruebaHexagonal.WebApi.Mappers
{
    public static class ArticuloAlmacenMapper
    {
        public static ArticuloAlmacenDto ToDto(this ArticuloAlmacen entity)
        {
            return new ArticuloAlmacenDto
            {
                IdArticulo = entity.IdArticulo,
                IdAlmacen = entity.IdAlmacen,
                StockAlmacen = entity.StockAlmacen
            };
        }
        public static IEnumerable<ArticuloAlmacenDto> ToDtoList(this IEnumerable<ArticuloAlmacen> entities)
        {
            return entities.Select(e => e.ToDto());
        }
        public static ArticuloAlmacen ToEntity(this ArticuloAlmacenDto dto)
        {
            return new ArticuloAlmacen
            {
                IdArticulo = dto.IdArticulo,
                IdAlmacen = dto.IdAlmacen,
                StockAlmacen = dto.StockAlmacen
            };
        }
    }
}
