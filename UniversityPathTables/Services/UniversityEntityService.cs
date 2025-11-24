using Microsoft.EntityFrameworkCore;
using UniversityPathTables.Context;
using UniversityPathTables.Models;

namespace UniversityPathTables.Services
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
            string parentPath = string.Empty;

            if (dto.ParentEntityId != null)
            {
                var parent = await this.GetByIdAsync(dto.ParentEntityId.Value);
                if (parent == null)
                    throw new Exception("Parent not found");
                parentPath = parent.FullPath;
            }
            var entity = new UniversityEntity() { Name = dto.Name, FullPath = parentPath };

            _context.UniversityEntities.Add(entity);
            await _context.SaveChangesAsync();

            entity.FullPath =
                parentPath != string.Empty ? $"{parentPath}/{entity.Id}" : entity.Id.ToString();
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

        public async Task<List<UniversityEntity>> GetByIdFullAsync(int id)
        {
            var existing = await _context.UniversityEntities.FindAsync(id);
            if (existing == null)
                throw new BadHttpRequestException("University Entity with this ID does not exist");

            var entities = await _context
                .UniversityEntities.Where(u => u.FullPath.Contains(existing.FullPath))
                .ToListAsync();

            return entities.OrderBy(x => x.FullPath).ToList();
        }
    }
}
