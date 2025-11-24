using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;

namespace UniversityMultiTable.Services
{
    public class UniversityService : IBaseService<University>
    {
        private readonly UniversityContext _context;

        public UniversityService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<University>> GetAllAsync()
        {
            return await _context.Universities.ToListAsync();
        }

        public async Task<University?> GetByIdAsync(int id)
        {
            return await _context.Universities.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<University> AddAsync(CreateDTO dto)
        {
            var university = new University() { Name = dto.Name };

            _context.Universities.Add(university);
            await _context.SaveChangesAsync();

            return university;
        }

        public async Task UpdateAsync(UpdateDTO dto)
        {
            var existing = await _context.Universities.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("University with this ID does not exist");

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Universities.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("University with this ID does not exist");

            _context.Universities.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<University?> GetByIdFullAsync(int id)
        {
            return await _context
                .Universities.Include(u => u.Faculties)
                .ThenInclude(f => f.Departments)
                .ThenInclude(d => d.Laboratories)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
