using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace FacultyMultiTable.Services
{
    public class FacultyService : IBaseService<Faculty>
    {
        private readonly UniversityContext _context;

        public FacultyService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Faculty>> GetAllAsync()
        {
            return await _context.Faculties.ToListAsync();
        }

        public async Task<Faculty?> GetByIdAsync(int id)
        {
            return await _context.Faculties.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Faculty> AddAsync(CreateDTO dto)
        {
            var Faculty = new Faculty() { Name = dto.Name, UniversityId = dto.ParentId };

            _context.Faculties.Add(Faculty);
            await _context.SaveChangesAsync();

            return Faculty;
        }

        public async Task UpdateAsync(UpdateDTO dto)
        {
            var existing = await _context.Faculties.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("Faculty with this ID does not exist");

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Faculties.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("Faculty with this ID does not exist");

            _context.Faculties.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<Faculty?> GetByIdFullAsync(int id)
        {
            return await _context
                .Faculties.Include(f => f.Departments)
                .ThenInclude(d => d.Laboratories)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
