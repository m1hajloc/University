using Microsoft.EntityFrameworkCore;
using UniversityNestedSet.Context;
using UniversityNestedSet.Models;

namespace UniversityNestedSet.Services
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
            if (dto.ParentEntityId.HasValue)
            {
                var parent = await this.GetByIdAsync(dto.ParentEntityId.Value);
                if (parent == null)
                    throw new BadHttpRequestException(
                        "Parent University Entity with that ID does not exist"
                    );
                var newEntity = new UniversityEntity()
                {
                    Name = dto.Name,
                    LeftVal = parent.RightVal,
                    RightVal = parent.RightVal + 1,
                };

                var entities = await _context
                    .UniversityEntities.Where(u =>
                        u.LeftVal > newEntity.LeftVal || u.RightVal >= newEntity.LeftVal
                    )
                    .ToListAsync();

                foreach (var entity in entities)
                {
                    if (entity.LeftVal > newEntity.LeftVal)
                        entity.LeftVal += 2;
                    if (entity.RightVal >= newEntity.LeftVal)
                        entity.RightVal += 2;
                }

                await _context.UniversityEntities.AddAsync(newEntity);
                await _context.SaveChangesAsync();
                return newEntity;
            }
            else
            {
                var max = await _context.UniversityEntities.MaxAsync(x => x.RightVal);
                var newEntity = new UniversityEntity()
                {
                    Name = dto.Name,
                    LeftVal = max + 1,
                    RightVal = max + 2,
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
                    u.LeftVal >= existing.LeftVal && u.LeftVal < existing.RightVal
                )
                .ToListAsync();

            return entities.OrderBy(x => x.LeftVal).ToList();
        }
    }
}
