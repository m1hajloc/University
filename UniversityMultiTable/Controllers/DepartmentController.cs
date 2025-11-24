using Microsoft.AspNetCore.Mvc;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IBaseService<Department> _service;

        public DepartmentController(IBaseService<Department> service)
        {
            _service = service;
        }

        // GET api/Department
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var departments = await _service.GetAllAsync();
            return Ok(departments);
        }

        // GET api/Department/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Department = await _service.GetByIdAsync(id);
            if (Department == null)
                return NotFound($"Department with id {id} not found.");

            return Ok(Department);
        }

        [HttpGet("{id:int}/full")]
        public async Task<IActionResult> GetFullHierarchy(int id)
        {
            var Department = await _service.GetByIdFullAsync(id);
            if (Department == null)
                return NotFound($"Department with id {id} not found.");

            return Ok(Department);
        }

        // POST api/Department
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var Department = await _service.AddAsync(dto);
            if (Department == null)
                return StatusCode(500, "Error while creating Department.");

            // ✅ vraćamo 201 Created i URL novog resursa
            return CreatedAtAction(nameof(GetById), new { id = Department.Id }, Department);
        }

        // PUT api/Department/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent(); // 204 success with no content
        }

        // DELETE api/Department/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
