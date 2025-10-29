using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHexagonal.Api.Domain.Entities
{
    public class Almacen
    {
        public int IdAlmacen { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public ICollection<ArticuloAlmacen>? ArticulosAlmacen { get; set; }
    }
}
