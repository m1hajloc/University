using Microsoft.AspNetCore.Mvc;
using UniversityAdjacencyList.Models;
using UniversityAdjacencyList.Services;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UniversityEntityController : ControllerBase
    {
        private readonly UniversityEntityService _service;

        public UniversityEntityController(UniversityEntityService service)
        {
            _service = service;
        }

        // GET api/universityEntity
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var entities = await _service.GetAllAsync();
            return Ok(entities);
        }

        // GET api/universityEntity/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var universityEntity = await _service.GetByIdAsync(id);
            if (universityEntity == null)
                return NotFound($"University Entity with id {id} not found.");

            return Ok(universityEntity);
        }

        [HttpGet("{id:int}/full")]
        public async Task<IActionResult> GetFullHierarchy(int id)
        {
            var universityEntity = await _service.GetByIdFullAsync(id);
            if (universityEntity == null)
                return NotFound($"University Entity with id {id} not found.");

            return Ok(universityEntity);
        }

        // POST api/universityEntity
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUniversityEntityDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var universityEntity = await _service.AddAsync(dto);
            if (universityEntity == null)
                return StatusCode(500, "Error while creating university entity.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = universityEntity.Id },
                universityEntity
            );
        }

        // PUT api/universityEntity/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUniversityEntityDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent();
        }

        // DELETE api/universityEntity/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
