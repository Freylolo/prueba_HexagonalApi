using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.Api.Application.Ports.Secundarios;
using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Application.Services
{
    public class ArticuloAlmacenService : IArticuloAlmacenService
    {
        private readonly IArticuloAlmacenRepository _repo;

        public ArticuloAlmacenService(IArticuloAlmacenRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> CrearAsync(int idArticulo, int idAlmacen, int stockAlmacen)
        {
            var entity = new ArticuloAlmacen
            {
                IdArticulo = idArticulo,
                IdAlmacen = idAlmacen,
                StockAlmacen = stockAlmacen,
                IdEstado = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            return await _repo.CrearAsync(entity);
        }
        public Task<ArticuloAlmacen?> ObtenerPorIdAsync(int id)
            => _repo.ObtenerPorIdAsync(id);

        public async Task<bool> ActualizarStockAsync(int id, int nuevoStock)
        {
            var existente = await _repo.ObtenerPorIdAsync(id);
            if (existente is null) return false;

            existente.StockAlmacen = nuevoStock;
            existente.FechaActualizacion = DateTime.UtcNow;

            return await _repo.ActualizarStockAsync(id, nuevoStock);
        }

        public async Task<bool> AnularAsync(int id)
        {
            var existente = await _repo.ObtenerPorIdAsync(id);
            if (existente is null) return false;

            return await _repo.AnularAsync(id);
        }
    }
}
