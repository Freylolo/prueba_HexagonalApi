using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Secundarios
{
    public interface IAlmacenRepository
    {
        Task<int> CrearAsync(Almacen entity);
        Task<Almacen?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Almacen>> ObtenerTodosAsync();
        Task<bool> ActualizarAsync(Almacen entity);
        Task<bool> EliminarAsync(int id);
    }
}
