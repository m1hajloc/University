using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

namespace DepartmentMultiTable.Services
{
    public class DepartmentService : IBaseService<Department>
    {
        private readonly UniversityContext _context;

        public DepartmentService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Department> AddAsync(CreateDTO dto)
        {
            var Department = new Department() { Name = dto.Name, FacultyId = dto.ParentId };

            _context.Departments.Add(Department);
            await _context.SaveChangesAsync();

            return Department;
        }

        public async Task UpdateAsync(UpdateDTO dto)
        {
            var existing = await _context.Departments.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("Department with this ID does not exist");

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Departments.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("Department with this ID does not exist");

            _context.Departments.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<Department?> GetByIdFullAsync(int id)
        {
            return await _context
                .Departments.Include(d => d.Laboratories)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
