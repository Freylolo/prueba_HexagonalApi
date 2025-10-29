using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Domain.Entities
{
    public class ArticuloAlmacen
    {
        public int Id { get; set; }
        public int IdArticulo { get; set; }
        public int IdAlmacen { get; set; }
        public int StockAlmacen { get; set; }
        public bool IdEstado { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
        public Articulo? Articulo { get; set; }
        public Almacen? Almacen { get; set; }
    }
}
