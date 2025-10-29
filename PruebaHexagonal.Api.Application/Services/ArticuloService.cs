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
    public class ArticuloService : IArticuloService
    {
        private readonly IArticuloRepository _repo;

        public ArticuloService(IArticuloRepository repo)
        {
            _repo = repo;
        }

        public Task<Articulo?> ObtenerPorIdAsync(int id) => _repo.ObtenerPorIdAsync(id);

        public Task<IEnumerable<Articulo>> ObtenerTodosAsync() => _repo.ObtenerTodosAsync();

        public async Task<int> CrearAsync(string codProductoSKU, string descripcionProducto)
        {
            var articulo = new Articulo
            {
                CodProductoSKU = codProductoSKU,
                DescripcionProducto = descripcionProducto
            };

            return await _repo.CrearAsync(articulo);
        }

        public async Task<bool> ActualizarAsync(int id, string codProductoSKU, string descripcionProducto)
        {
            var existente = await _repo.ObtenerPorIdAsync(id);
            if (existente is null) return false;

            existente.CodProductoSKU = codProductoSKU;
            existente.DescripcionProducto = descripcionProducto;

            return await _repo.ActualizarAsync(existente);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var existente = await _repo.ObtenerPorIdAsync(id);
            if (existente is null) return false;

            return await _repo.EliminarAsync(id);
        }
    }
}
