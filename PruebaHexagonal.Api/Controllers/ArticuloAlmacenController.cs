using Microsoft.AspNetCore.Mvc;
using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.Api.Domain.Entities;
using PruebaHexagonal.WebApi.DTOs;
using PruebaHexagonal.WebApi.Mappers;

namespace PruebaHexagonal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloAlmacenController : ControllerBase
    {
        private readonly IArticuloAlmacenService _service;

        public ArticuloAlmacenController(IArticuloAlmacenService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] ArticuloAlmacenDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = request.ToEntity();

            var newId = await _service.CrearAsync(
                entity.IdArticulo,
                entity.IdAlmacen,
                entity.StockAlmacen
            );
            var created = await _service.ObtenerPorIdAsync(newId);

            return CreatedAtAction(nameof(ObtenerPorId), new { id = newId }, created?.ToDto());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var result = await _service.ObtenerPorIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id:int}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int nuevoStock)
        {
            var actualizado = await _service.ActualizarStockAsync(id, nuevoStock);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Anular(int id)
        {
            var anulado = await _service.AnularAsync(id);
            if (!anulado) return NotFound();
            return NoContent();
        }
    }
}
