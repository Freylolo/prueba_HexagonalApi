using Microsoft.AspNetCore.Mvc;
using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.WebApi.DTOs;
using PruebaHexagonal.WebApi.Mappers;

namespace PruebaHexagonal.WebApi.Controllers
{
    /// Controlador para gestionar artículos (productos).
    /// Permite crear, consultar, actualizar y eliminar artículos.
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloController : ControllerBase
    {
        private readonly IArticuloService _service;

        public ArticuloController(IArticuloService service)
        {
            _service = service;
        }

        /// Obtiene todos los artículos registrados.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos()
        {
            var articulos = await _service.ObtenerTodosAsync();
            return Ok(articulos.Select(a => a.ToDto()));
        }

        /// Obtiene un artículo por su identificador.
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var articulo = await _service.ObtenerPorIdAsync(id);
            return articulo is not null
                ? Ok(articulo.ToDto())
                : NotFound(new { message = $"No se encontró el artículo con ID {id}." });
        }

        /// Crea un nuevo artículo.
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Crear([FromBody] ArticuloDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var entity = request.ToEntity();
                var newId = await _service.CrearAsync(entity.CodProductoSKU, entity.DescripcionProducto);
                var created = await _service.ObtenerPorIdAsync(newId);

                return CreatedAtAction(nameof(ObtenerPorId), new { id = newId }, created?.ToDto());
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// Actualiza un artículo existente.
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ArticuloDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var actualizado = await _service.ActualizarAsync(id, request.CodProductoSKU, request.DescripcionProducto);

                return actualizado
                    ? NoContent()
                    : NotFound(new { message = $"No se encontró el artículo con ID {id}." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// Elimina un artículo por su identificador.
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            return eliminado
                ? NoContent()
                : NotFound(new { message = $"No se encontró el artículo con ID {id}." });
        }
    }
}
