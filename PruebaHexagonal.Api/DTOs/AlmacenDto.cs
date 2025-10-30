using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace PruebaHexagonal.WebApi.DTOs
{
    [JsonObject]
    public class AlmacenDto
    {
        [JsonProperty("idAlmacen")]
        public int IdAlmacen { get; set; }

        [JsonProperty("descripcion")]
        [Required(ErrorMessage = "La descripción del almacén es obligatoria.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 3 y 100 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
