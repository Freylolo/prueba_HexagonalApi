using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using PruebaHexagonal.Api.Application.Ports.Secundarios;
using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Infraestructure.Persistence.Repository
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly string _cs;

        public ArticuloRepository(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<int> CrearAsync(Articulo entity)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_CrearArticulo", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_CodProductoSKU", entity.CodProductoSKU);
            cmd.Parameters.AddWithValue("p_DescripcionProducto", entity.DescripcionProducto);
            cmd.Parameters.AddWithValue("p_FechaCreacion", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            var outputId = new MySqlParameter("p_IdProductoSKU", MySqlDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(outputId.Value ?? 0);
        }

        public async Task<Articulo?> ObtenerPorIdAsync(int id)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ObtenerArticuloPorId", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdProductoSKU", id);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync()) return Map(rd);
            return null;
        }

        public async Task<IEnumerable<Articulo>> ObtenerTodosAsync()
        {
            var lista = new List<Articulo>();

            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ObtenerTodosArticulos", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();

            while (await rd.ReadAsync())
            {
                lista.Add(Map(rd));
            }

            return lista;
        }

        public async Task<bool> ActualizarAsync(Articulo entity)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ActualizarArticulo", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdProductoSKU", entity.IdProductoSKU);
            cmd.Parameters.AddWithValue("p_CodProductoSKU", entity.CodProductoSKU);
            cmd.Parameters.AddWithValue("p_DescripcionProducto", entity.DescripcionProducto);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_EliminarArticulo", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdProductoSKU", id);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        private static Articulo Map(DbDataReader r) => new Articulo
        {
            IdProductoSKU = Convert.ToInt32(r["IdProductoSKU"]),
            CodProductoSKU = Convert.ToString(r["CodProductoSKU"]) ?? string.Empty,
            DescripcionProducto = Convert.ToString(r["DescripcionProducto"]) ?? string.Empty,
        };
    }
}
