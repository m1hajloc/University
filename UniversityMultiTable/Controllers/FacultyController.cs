using Microsoft.AspNetCore.Mvc;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacultyController : ControllerBase
    {
        private readonly IBaseService<Faculty> _service;

        public FacultyController(IBaseService<Faculty> service)
        {
            _service = service;
        }

        // GET api/faculty
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var faculties = await _service.GetAllAsync();
            return Ok(faculties);
        }

        // GET api/faculty/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var faculty = await _service.GetByIdAsync(id);
            if (faculty == null)
                return NotFound($"faculty with id {id} not found.");

            return Ok(faculty);
        }

        [HttpGet("{id:int}/full")]
        public async Task<IActionResult> GetFullHierarchy(int id)
        {
            var faculty = await _service.GetByIdFullAsync(id);
            if (faculty == null)
                return NotFound($"Faculty with id {id} not found.");

            return Ok(faculty);
        }

        // POST api/faculty
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var faculty = await _service.AddAsync(dto);
            if (faculty == null)
                return StatusCode(500, "Error while creating faculty.");

            // ✅ vraćamo 201 Created i URL novog resursa
            return CreatedAtAction(nameof(GetById), new { id = faculty.Id }, faculty);
        }

        // PUT api/faculty/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent(); // 204 success with no content
        }

        // DELETE api/faculty/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
