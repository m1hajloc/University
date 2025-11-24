using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace LaboratoryMultiTable.Services
{
    public class LaboratoryService : IBaseService<Laboratory>
    {
        private readonly UniversityContext _context;

        public LaboratoryService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Laboratory>> GetAllAsync()
        {
            return await _context.Laboratories.ToListAsync();
        }

        public async Task<Laboratory?> GetByIdAsync(int id)
        {
            return await _context.Laboratories.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Laboratory> AddAsync(CreateDTO dto)
        {
            var Laboratory = new Laboratory() { Name = dto.Name, DepartmentId = dto.ParentId };

            _context.Laboratories.Add(Laboratory);
            await _context.SaveChangesAsync();

            return Laboratory;
        }

        public async Task UpdateAsync(UpdateDTO dto)
        {
            var existing = await _context.Laboratories.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("Laboratory with this ID does not exist");

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Laboratories.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("Laboratory with this ID does not exist");

            _context.Laboratories.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<Laboratory?> GetByIdFullAsync(int id)
        {
            return await _context.Laboratories.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
