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
    public class AlmacenService : IAlmacenService
    {
        private readonly IAlmacenRepository _repo;

        public AlmacenService(IAlmacenRepository repo)
        {
            _repo = repo;
        }

        public Task<Almacen?> ObtenerPorIdAsync(int id) => _repo.ObtenerPorIdAsync(id);

        public Task<IEnumerable<Almacen>> ObtenerTodosAsync() => _repo.ObtenerTodosAsync();

        public async Task<int> CrearAsync(string descripcion)
        {
            var almacen = new Almacen { Descripcion = descripcion };
            return await _repo.CrearAsync(almacen);
        }

        public async Task<bool> ActualizarAsync(int id, string descripcion)
        {
            var existente = await _repo.ObtenerPorIdAsync(id);
            if (existente is null) return false;

            existente.Descripcion = descripcion;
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
