using Microsoft.AspNetCore.Mvc;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UniversityController : ControllerBase
    {
        private readonly IBaseService<University> _service;

        public UniversityController(IBaseService<University> service)
        {
            _service = service;
        }

        // GET api/university
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var universities = await _service.GetAllAsync();
            return Ok(universities);
        }

        // GET api/university/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var university = await _service.GetByIdAsync(id);
            if (university == null)
                return NotFound($"University with id {id} not found.");

            return Ok(university);
        }

        [HttpGet("{id:int}/full")]
        public async Task<IActionResult> GetFullHierarchy(int id)
        {
            var university = await _service.GetByIdFullAsync(id);
            if (university == null)
                return NotFound($"University with id {id} not found.");

            return Ok(university);
        }

        // POST api/university
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var university = await _service.AddAsync(dto);
            if (university == null)
                return StatusCode(500, "Error while creating university.");

            // ✅ vraćamo 201 Created i URL novog resursa
            return CreatedAtAction(nameof(GetById), new { id = university.Id }, university);
        }

        // PUT api/university/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent(); // 204 success with no content
        }

        // DELETE api/university/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
