using Microsoft.AspNetCore.Mvc;
using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.WebApi.DTOs;
using PruebaHexagonal.WebApi.Mappers;

namespace PruebaHexagonal.WebApi.Controllers
{
        /// Controlador para gestionar los almacenes.
        /// Permite crear, consultar, actualizar y eliminar almacenes.
        [ApiController]
        [Route("api/[controller]")]
        public class AlmacenController : ControllerBase
        {
            private readonly IAlmacenService _service;

            public AlmacenController(IAlmacenService service)
            {
                _service = service;
            }

            /// Obtiene todos los almacenes registrados.
            [HttpGet]
            [ProducesResponseType(StatusCodes.Status200OK)]
            public async Task<IActionResult> ObtenerTodos()
            {
                var almacenes = await _service.ObtenerTodosAsync();
                return Ok(almacenes.Select(a => a.ToDto()));
            }

            /// Obtiene un almacén por su identificador.
            [HttpGet("{id:int}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> ObtenerPorId(int id)
            {
                var almacen = await _service.ObtenerPorIdAsync(id);
                return almacen is not null
                    ? Ok(almacen.ToDto())
                    : NotFound(new { message = $"No se encontró el almacén con ID {id}." });
            }

          
            /// Crea un nuevo almacén.
            [HttpPost]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> Crear([FromBody] AlmacenDto request)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var entity = request.ToEntity();
                    var newId = await _service.CrearAsync(entity.Descripcion);
                    var created = await _service.ObtenerPorIdAsync(newId);

                    return CreatedAtAction(nameof(ObtenerPorId), new { id = newId }, created?.ToDto());
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            /// Actualiza los datos de un almacén existente.
            [HttpPut("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> Actualizar(int id, [FromBody] AlmacenDto request)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var actualizado = await _service.ActualizarAsync(id, request.Descripcion);

                    return actualizado
                        ? NoContent()
                        : NotFound(new { message = $"No se encontró el almacén con ID {id}." });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            /// Elimina un almacén por su identificador.
            [HttpDelete("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> Eliminar(int id)
            {
                var eliminado = await _service.EliminarAsync(id);

                return eliminado
                    ? NoContent()
                    : NotFound(new { message = $"No se encontró el almacén con ID {id}." });
            }
        }
}
