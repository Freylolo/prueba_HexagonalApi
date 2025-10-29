using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Secundarios
{
    public interface IArticuloRepository
    {
        Task<int> CrearAsync(Articulo entity);
        Task<Articulo?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Articulo>> ObtenerTodosAsync();
        Task<bool> ActualizarAsync(Articulo entity);
        Task<bool> EliminarAsync(int id);
    }
}
