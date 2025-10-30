using PruebaHexagonal.Api.Domain.Entities;
using PruebaHexagonal.WebApi.DTOs;

namespace PruebaHexagonal.WebApi.Mappers
{
    public static class AlmacenMapper
    {
        public static AlmacenDto ToDto(this Almacen entity)
        {
            return new AlmacenDto
            {
                IdAlmacen = entity.IdAlmacen,
                Descripcion = entity.Descripcion
            };
        }

        public static Almacen ToEntity(this AlmacenDto dto)
        {
            return new Almacen
            {
                IdAlmacen = dto.IdAlmacen,
                Descripcion = dto.Descripcion
            };
        }
    }
}
