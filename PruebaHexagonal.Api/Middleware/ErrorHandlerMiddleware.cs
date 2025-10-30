using PruebaHexagonal.WebApi.Exceptions;
using PruebaHexagonal.WebApi.Models;
using System.Net;
using System.Text.Json;

namespace PruebaHexagonal.WebApi.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Intenta ejecutar el siguiente middleware en el pipeline
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                DefaultResponse defaultResponse;

                switch (error)
                {
                    // --- Tu Excepción Personalizada (BadRequest) ---
                    case RequestException e:
                        response.StatusCode = (int)HttpStatusCode.BadRequest; // 400
                        defaultResponse = new DefaultResponse(false, e.Code, e.Message);
                        break;
                    case ArgumentException e:
                        response.StatusCode = (int)HttpStatusCode.BadRequest; // 400
                        defaultResponse = new DefaultResponse(false, "A-E01", e.Message);
                        break;
                    // --- Caso Default (Error No Controlado) ---
                    default:
                        response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500
                        defaultResponse = new DefaultResponse(false, "E-E01", "Ha ocurrido un error inesperado en el servidor.");
                        break;
                }


                var result = JsonSerializer.Serialize(defaultResponse, new JsonSerializerOptions
                {
                    // Opcional: para que el JSON se vea bonito (camelCase)
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                // Escribimos el resultado en el body de la respuesta
                await response.WriteAsync(result);
            }
        }
    }
}
