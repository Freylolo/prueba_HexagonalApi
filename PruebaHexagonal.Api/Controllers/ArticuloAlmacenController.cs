using Microsoft.AspNetCore.Mvc;
using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.Api.Domain.Entities;
using PruebaHexagonal.WebApi.DTOs;
using PruebaHexagonal.WebApi.Mappers;

namespace PruebaHexagonal.WebApi.Controllers
{
    /// <summary>
    /// Controlador para gestionar las relaciones entre artículos y almacenes.
    /// Permite crear, consultar, actualizar el stock y anular registros.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloAlmacenController : ControllerBase
    {
        private readonly IArticuloAlmacenService _service;

        /// Constructor: inyecta el servicio de dominio correspondiente.
        public ArticuloAlmacenController(IArticuloAlmacenService service)
        {
            _service = service;
        }

        /// Crea una nueva relación entre artículo y almacén.
        /// <param name="request">Datos del artículo-almacén a crear.</param>
        /// <returns>Devuelve el registro creado.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Crear([FromBody] ArticuloAlmacenDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = request.ToEntity();

            try
            {
                var newId = await _service.CrearAsync(
                    entity.IdArticulo,
                    entity.IdAlmacen,
                    entity.StockAlmacen
                );

                var created = await _service.ObtenerPorIdAsync(newId);

                return CreatedAtAction(nameof(ObtenerPorId), new { id = newId }, created?.ToDto());
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// Obtiene un registro de artículo-almacén por su identificador.
        /// <param name="id">Identificador del registro.</param>
        /// <returns>Devuelve el registro si existe.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var result = await _service.ObtenerPorIdAsync(id);

            return result is not null
                ? Ok(result.ToDto())
                : NotFound();
        }

        /// Actualiza el stock de un artículo en un almacén.
        /// <param name="id">Identificador del registro.</param>
        /// <param name="nuevoStock">Nuevo valor de stock.</param>
        /// <returns>Devuelve 204 si se actualizó correctamente.</returns>
        [HttpPut("{id:int}/stock")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int nuevoStock)
        {
            try
            {
                var actualizado = await _service.ActualizarStockAsync(id, nuevoStock);
                return actualizado
                    ? NoContent()
                    : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// Anula (elimina lógicamente o físicamente) un registro de artículo-almacén.
        /// <param name="id">Identificador del registro.</param>
        /// <returns>Devuelve 204 si se eliminó correctamente.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Anular(int id)
        {
            var anulado = await _service.AnularAsync(id);

            return anulado
                ? NoContent()
                : NotFound();
        }
    }
}
