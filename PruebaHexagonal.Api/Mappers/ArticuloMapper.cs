using PruebaHexagonal.Api.Domain.Entities;
using PruebaHexagonal.WebApi.DTOs;

namespace PruebaHexagonal.WebApi.Mappers
{
    public static class ArticuloMapper
    {
        public static ArticuloDto ToDto(this Articulo entity)
        {
            return new ArticuloDto
            {
                IdProductoSKU = entity.IdProductoSKU,
                CodProductoSKU = entity.CodProductoSKU,
                DescripcionProducto = entity.DescripcionProducto
            };
        }

        public static Articulo ToEntity(this ArticuloDto dto)
        {
            return new Articulo
            {
                IdProductoSKU = dto.IdProductoSKU,
                CodProductoSKU = dto.CodProductoSKU,
                DescripcionProducto = dto.DescripcionProducto
            };
        }
    }
}
