using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Ports.Primarios
{
    public interface IArticuloAlmacenService
    {
        Task<int> CrearAsync(int idArticulo, int idAlmacen, int stockAlmacen);
        Task<ArticuloAlmacen?> ObtenerPorIdAsync(int id);
        Task<bool> ActualizarStockAsync(int id, int nuevoStock);
        Task<bool> AnularAsync(int id);
    }
}
