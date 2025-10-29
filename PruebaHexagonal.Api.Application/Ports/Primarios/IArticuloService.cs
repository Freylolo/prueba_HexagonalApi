using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Primarios
{
    public interface IArticuloService
    {
        Task<int> CrearAsync(string codProductoSKU, string descripcionProducto);
        Task<Articulo?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Articulo>> ObtenerTodosAsync();
        Task<bool> ActualizarAsync(int id, string codProductoSKU, string descripcionProducto);
        Task<bool> EliminarAsync(int id);
    }
}
