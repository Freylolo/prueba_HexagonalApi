using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Domain.Entities
{
    public class Articulo
    {
        public int IdProductoSKU { get; set; }
        public string CodProductoSKU { get; set; } = string.Empty;
        public string DescripcionProducto { get; set; } = string.Empty;
        public ICollection<ArticuloAlmacen>? ArticulosAlmacen { get; set; }
    }
}
