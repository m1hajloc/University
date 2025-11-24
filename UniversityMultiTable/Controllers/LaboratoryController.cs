using Microsoft.AspNetCore.Mvc;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LaboratoryController : ControllerBase
    {
        private readonly IBaseService<Laboratory> _service;

        public LaboratoryController(IBaseService<Laboratory> service)
        {
            _service = service;
        }

        // GET api/Laboratory
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var laboratories = await _service.GetAllAsync();
            return Ok(laboratories);
        }

        // GET api/Laboratory/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Laboratory = await _service.GetByIdAsync(id);
            if (Laboratory == null)
                return NotFound($"Laboratory with id {id} not found.");

            return Ok(Laboratory);
        }

        [HttpGet("{id:int}/full")]
        public async Task<IActionResult> GetFullHierarchy(int id)
        {
            var Laboratory = await _service.GetByIdFullAsync(id);
            if (Laboratory == null)
                return NotFound($"Laboratory with id {id} not found.");

            return Ok(Laboratory);
        }

        // POST api/Laboratory
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var Laboratory = await _service.AddAsync(dto);
            if (Laboratory == null)
                return StatusCode(500, "Error while creating Laboratory.");

            // ✅ vraćamo 201 Created i URL novog resursa
            return CreatedAtAction(nameof(GetById), new { id = Laboratory.Id }, Laboratory);
        }

        // PUT api/Laboratory/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent(); // 204 success with no content
        }

        // DELETE api/Laboratory/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
