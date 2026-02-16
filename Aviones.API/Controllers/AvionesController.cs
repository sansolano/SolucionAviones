using Microsoft.AspNetCore.Mvc;
using Aviones.API.Models;
using Aviones.API.Repositories;

namespace Aviones.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvionesController : ControllerBase
    {
        private readonly IAvionRepository _repository;

        public AvionesController(IAvionRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _repository.GetAll();
            return Ok(lista);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var avion = await _repository.GetById(id);

            if (avion == null)
                return NotFound();

            return Ok(avion);
        }


        [HttpPost]
        public async Task<IActionResult> Create(Avion avion)
        {
            var creado = await _repository.Create(avion);

            return CreatedAtAction(nameof(GetById),
                new { id = creado.Id }, creado);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, Avion avion)
        {
            if (id != avion.Id)
                return BadRequest();

            await _repository.Update(avion);

            return NoContent();
        }


        [HttpGet("activos")]
        public async Task<IActionResult> GetActivos()
        {
            var lista = await _repository.GetActivos();
            return Ok(lista);
        }


        [HttpGet("inactivos")]
        public async Task<IActionResult> GetInactivos()
        {
            var lista = await _repository.GetInactivos();
            return Ok(lista);
        }


        [HttpPut("inactivar/{id}")]
        public async Task<IActionResult> Inactivar(int id)
        {
            var avion = await _repository.GetById(id);

            if (avion == null)
                return NotFound();

            await _repository.Inactivar(id);

            return NoContent();
        }


        [HttpPut("activar/{id}")]
        public async Task<IActionResult> Activar(int id)
        {
            var avion = await _repository.GetById(id);

            if (avion == null)
                return NotFound();

            await _repository.Activar(id);

            return NoContent();
        }
    }
}
