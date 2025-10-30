using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace PruebaHexagonal.WebApi.DTOs
{
    [JsonObject]
    public class ArticuloDto
    {
        [JsonProperty("idProductoSKU")]
        public int IdProductoSKU { get; set; }

        [JsonProperty("codProductoSKU")]
        [Required(ErrorMessage = "El código SKU es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El código SKU debe tener entre 3 y 50 caracteres.")]
        public string CodProductoSKU { get; set; } = string.Empty;

        [JsonProperty("descripcionProducto")]
        [Required(ErrorMessage = "La descripción del producto es obligatoria.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "La descripción debe tener al menos 5 caracteres.")]
        public string DescripcionProducto { get; set; } = string.Empty;
    }
}
