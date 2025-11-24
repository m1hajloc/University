using Microsoft.AspNetCore.Mvc;
using ProfessorMultiTable.Services;
using UniversityMultiTable.Models;

namespace UniversityMultiTable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessorController : ControllerBase
    {
        private readonly ProfessorService _service;

        public ProfessorController(ProfessorService service)
        {
            _service = service;
        }

        // GET api/Professor
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var professors = await _service.GetAllAsync();
            return Ok(professors);
        }

        // GET api/Professor/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Professor = await _service.GetByIdAsync(id);
            if (Professor == null)
                return NotFound($"Professor with id {id} not found.");

            return Ok(Professor);
        }

        // POST api/Professor
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProfessorCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var Professor = await _service.AddAsync(dto);
            if (Professor == null)
                return StatusCode(500, "Error while creating Professor.");

            // ✅ vraćamo 201 Created i URL novog resursa
            return CreatedAtAction(nameof(GetById), new { id = Professor.Id }, Professor);
        }

        // PUT api/Professor/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProfessorUpdateDTO dto)
        {
            if (dto.Id != id)
                return BadRequest("ID mismatch between URL and body.");

            await _service.UpdateAsync(dto);
            return NoContent(); // 204 success with no content
        }

        // DELETE api/Professor/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        // GET api/Professor/5/University
        [HttpGet("{id:int}/University")]
        public async Task<IActionResult> GetByUniversityId(int id)
        {
            var professors = await _service.GetByUniversityIdFullAsync(id);
            return Ok(professors);
        }

        // GET api/Professor/5/Faculty
        [HttpGet("{id:int}/Faculty")]
        public async Task<IActionResult> GetByFacultyId(int id)
        {
            var professors = await _service.GetByFacultyIdFullAsync(id);
            return Ok(professors);
        }

        // GET api/Professor/5/Department
        [HttpGet("{id:int}/Department")]
        public async Task<IActionResult> GetByDepartmentId(int id)
        {
            var professors = await _service.GetByDepartmentIdFullAsync(id);
            return Ok(professors);
        }

        // GET api/Professor/5/Laboratory
        [HttpGet("{id:int}/Laboratory")]
        public async Task<IActionResult> GetByLaboratoryId(int id)
        {
            var professors = await _service.GetByLaboratoryIdFullAsync(id);
            return Ok(professors);
        }
    }
}
