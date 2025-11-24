using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;

namespace ProfessorMultiTable.Services
{
    public class ProfessorService
    {
        private readonly UniversityContext _context;

        public ProfessorService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Professor>> GetAllAsync()
        {
            return await _context.Professors.ToListAsync();
        }

        public async Task<Professor?> GetByIdAsync(int id)
        {
            return await _context.Professors.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Professor> AddAsync(ProfessorCreateDTO dto)
        {
            var Professor = new Professor()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DepartmentId = dto.DepartmentId,
                FacultyId = dto.FacultyId,
                LaboratoryId = dto.LaboratoryId,
                UniversityId = dto.UniversityId,
            };

            _context.Professors.Add(Professor);
            await _context.SaveChangesAsync();

            return Professor;
        }

        public async Task UpdateAsync(ProfessorUpdateDTO dto)
        {
            var existing = await _context.Professors.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("Professor with this ID does not exist");

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.DepartmentId = dto.DepartmentId;
            existing.FacultyId = dto.FacultyId;
            existing.LaboratoryId = dto.LaboratoryId;
            existing.UniversityId = dto.UniversityId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Professors.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("Professor with this ID does not exist");

            _context.Professors.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<Professor?> GetByIdFullAsync(int id)
        {
            return await _context.Professors.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<Professor>> GetByUniversityIdFullAsync(int id)
        {
            return await _context.Professors.Where(u => u.UniversityId == id).ToListAsync();
        }

        public async Task<List<Professor>> GetByFacultyIdFullAsync(int id)
        {
            return await _context.Professors.Where(u => u.FacultyId == id).ToListAsync();
        }

        public async Task<List<Professor>> GetByDepartmentIdFullAsync(int id)
        {
            return await _context.Professors.Where(u => u.DepartmentId == id).ToListAsync();
        }

        public async Task<List<Professor>> GetByLaboratoryIdFullAsync(int id)
        {
            return await _context.Professors.Where(u => u.LaboratoryId == id).ToListAsync();
        }
    }
}
