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
    public class AlmacenRepository : IAlmacenRepository
    {
        private readonly string _cs;

        public AlmacenRepository(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<int> CrearAsync(Almacen entity)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_CrearAlmacen", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_Descripcion", entity.Descripcion);
            cmd.Parameters.AddWithValue("p_FechaCreacion", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            var outputId = new MySqlParameter("p_IdAlmacen", MySqlDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(outputId.Value ?? 0);
        }

        public async Task<Almacen?> ObtenerPorIdAsync(int id)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ObtenerAlmacenPorId", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdAlmacen", id);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync()) return Map(rd);
            return null;
        }

        public async Task<IEnumerable<Almacen>> ObtenerTodosAsync()
        {
            var lista = new List<Almacen>();

            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ObtenerTodosAlmacenes", con)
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

        public async Task<bool> ActualizarAsync(Almacen entity)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ActualizarAlmacen", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdAlmacen", entity.IdAlmacen);
            cmd.Parameters.AddWithValue("p_Descripcion", entity.Descripcion);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_EliminarAlmacen", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_IdAlmacen", id);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        private static Almacen Map(DbDataReader r) => new Almacen
        {
            IdAlmacen = Convert.ToInt32(r["IdAlmacen"]),
            Descripcion = Convert.ToString(r["Descripcion"]) ?? string.Empty,
        };
    }
}
