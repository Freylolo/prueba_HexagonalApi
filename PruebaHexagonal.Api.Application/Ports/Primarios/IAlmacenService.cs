using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Primarios
{
    public interface IAlmacenService
    {
        Task<int> CrearAsync(string descripcion);
        Task<Almacen?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Almacen>> ObtenerTodosAsync();
        Task<bool> ActualizarAsync(int id, string descripcion);
        Task<bool> EliminarAsync(int id);
    }
}
