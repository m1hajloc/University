using Microsoft.EntityFrameworkCore;
using UniversityAdjacencyList.Models;
using UniversityMultiTable.Context;

namespace UniversityAdjacencyList.Services
{
    public class UniversityEntityService
    {
        public readonly UniversityContext _context;

        public UniversityEntityService(UniversityContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UniversityEntity>> GetAllAsync()
        {
            return await _context.UniversityEntities.AsNoTracking().ToListAsync();
        }

        public async Task<UniversityEntity?> GetByIdAsync(int id)
        {
            return await _context.UniversityEntities.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UniversityEntity> AddAsync(CreateUniversityEntityDTO dto)
        {
            var entity = new UniversityEntity()
            {
                Name = dto.Name,
                ParentEntityId = dto.ParentEntityId,
            };

            _context.UniversityEntities.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task UpdateAsync(UpdateUniversityEntityDTO dto)
        {
            var existing = await _context.UniversityEntities.FindAsync(dto.Id);
            if (existing == null)
                throw new BadHttpRequestException("University Entity with this ID does not exist");

            existing.Name = dto.Name;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.UniversityEntities.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("University Entity with this ID does not exist");

            _context.UniversityEntities.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<UniversityEntity?> GetByIdFullAsync(int id)
        {
            var root = await _context
                .UniversityEntities.Include(u => u.Professors)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (root == null)
                return null;

            await LoadChildrenRecursively(root);

            return root;
        }

        private async Task LoadChildrenRecursively(UniversityEntity parent)
        {
            var children = await _context
                .UniversityEntities.Include(u => u.Professors)
                .Where(c => c.ParentEntityId == parent.Id)
                .ToListAsync();

            parent.Children = children;

            foreach (var child in children)
                await LoadChildrenRecursively(child);
        }
    }
}
