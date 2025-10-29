using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using PruebaHexagonal.Api.Application.Ports.Secundarios;
using PruebaHexagonal.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Infraestructure.Persistence.Repository
{
    public class ArticuloAlmacenRepository : IArticuloAlmacenRepository
    {
        private readonly string _cs;

        public ArticuloAlmacenRepository(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("DefaultConnection")
                 ?? throw new ArgumentNullException(nameof(configuration));
        }
        public async Task<int> CrearAsync(ArticuloAlmacen entity)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_CrearArticuloAlmacen", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("p_IdArticulo", entity.IdArticulo);
            cmd.Parameters.AddWithValue("p_IdAlmacen", entity.IdAlmacen);
            cmd.Parameters.AddWithValue("p_StockAlmacen", entity.StockAlmacen);
            cmd.Parameters.AddWithValue("p_IdEstado", entity.IdEstado);
            cmd.Parameters.AddWithValue("p_FechaCreacion", entity.FechaCreacion);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", entity.FechaActualizacion);

            var outputId = new MySqlParameter("p_Id", MySqlDbType.Int32) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outputId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(outputId.Value ?? 0);
        }
         public async Task<ArticuloAlmacen?> ObtenerPorIdAsync(int id)
         {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ObtenerArticuloAlmacenPorId", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("p_Id", id);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync()) return Map(rd);
            return null;
        }
        public async Task<bool> ActualizarStockAsync(int id, int nuevoStock)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_ActualizarStockArticuloAlmacen", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("p_Id", id);
            cmd.Parameters.AddWithValue("p_StockAlmacen", nuevoStock);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }
        public async Task<bool> AnularAsync(int id)
        {
            using var con = new MySqlConnection(_cs);
            using var cmd = new MySqlCommand("sp_AnularArticuloAlmacen", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("p_Id", id);
            cmd.Parameters.AddWithValue("p_IdEstado", false);
            cmd.Parameters.AddWithValue("p_FechaActualizacion", DateTime.UtcNow);

            await con.OpenAsync();
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }
        private static ArticuloAlmacen Map(DbDataReader r) => new ArticuloAlmacen
        {
            Id = Convert.ToInt32(r["Id"]),
            IdArticulo = Convert.ToInt32(r["IdArticulo"]),
            IdAlmacen = Convert.ToInt32(r["IdAlmacen"]),
            StockAlmacen = Convert.ToInt32(r["StockAlmacen"]),
            IdEstado = Convert.ToBoolean(r["IdEstado"]),
            FechaCreacion = Convert.ToDateTime(r["FechaCreacion"]),
            FechaActualizacion = Convert.ToDateTime(r["FechaActualizacion"])
        };
    }
}
