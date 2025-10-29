using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Secundarios
{
    public interface IArticuloAlmacenRepository
    {
        Task<int> CrearAsync(ArticuloAlmacen entity);
        Task<ArticuloAlmacen?> ObtenerPorIdAsync(int id);
        Task<bool> ActualizarStockAsync(int id, int nuevoStock);
        Task<bool> AnularAsync(int id);
    }
}
