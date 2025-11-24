using Microsoft.EntityFrameworkCore;
using UniversityFlatTable.Context;
using UniversityFlatTable.Models;

namespace UniversityFlatTable.Services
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
            if (dto.ParentEntityId.HasValue || dto.ParentEntityId == 0)
            {
                var parent = await this.GetByIdAsync(dto.ParentEntityId.Value);
                if (parent == null)
                    throw new BadHttpRequestException(
                        "Parent University Entity with that ID does not exist"
                    );

                var newEntity = new UniversityEntity()
                {
                    Name = dto.Name,
                    Level = parent.Level + 1,
                    DisplayOrder = parent.DisplayOrder + 1,
                };

                var entities = await _context
                    .UniversityEntities.Where(u => u.DisplayOrder >= newEntity.DisplayOrder)
                    .ToListAsync();

                foreach (var entity in entities)
                    entity.DisplayOrder += 1;

                await _context.UniversityEntities.AddAsync(newEntity);
                await _context.SaveChangesAsync();
                return newEntity;
            }
            else
            {
                var max = await _context.UniversityEntities.MaxAsync(x => x.DisplayOrder);
                var newEntity = new UniversityEntity()
                {
                    Name = dto.Name,
                    Level = 0,
                    DisplayOrder = max++,
                };
                await _context.UniversityEntities.AddAsync(newEntity);
                await _context.SaveChangesAsync();
                return newEntity;
            }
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
                .UniversityEntities.Where(u =>
                    u.DisplayOrder > existing.DisplayOrder && u.Level <= existing.Level
                )
                .ToListAsync();

            var selectTo = entities.MinBy(u => u.DisplayOrder);

            var displayOrderTo =
                selectTo != null
                    ? selectTo.DisplayOrder
                    : await _context.UniversityEntities.MaxAsync(x => x.DisplayOrder);

            var toReturn = await _context
                .UniversityEntities.Where(u =>
                    u.DisplayOrder >= existing.DisplayOrder && u.DisplayOrder < displayOrderTo
                )
                .ToListAsync();

            return toReturn.OrderBy(x => x.DisplayOrder).ToList();
        }
    }
}
