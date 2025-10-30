using System.Text.Json.Serialization;

namespace PruebaHexagonal.WebApi.Models
{
    public class DefaultResponse
    {

        [JsonPropertyName("procesoExitoso")]
        public bool ProcesoExitoso { get; set; }

        [JsonPropertyName("codigoRespuesta")]
        public string CodigoRespuesta { get; set; }

        [JsonPropertyName("mensajeRepuesta")]
        public string MensajeRepuesta { get; set; }

        public DefaultResponse(bool exitoso, string codigo, string mensaje)
        {
            ProcesoExitoso = exitoso;
            CodigoRespuesta = codigo;
            MensajeRepuesta = mensaje;
        }
    }
}
