using Microsoft.EntityFrameworkCore;
using UniversityBridgeTable.Context;
using UniversityBridgeTable.Models;

namespace UniversityBridgeTable.Services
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
            var newEntity = new UniversityEntity() { Name = dto.Name };

            await _context.UniversityEntities.AddAsync(newEntity);
            await _context.SaveChangesAsync();

            if (dto.ParentEntityId.HasValue)
            {
                var parent = await _context
                    .UniversityEntities.Include(x => x.DescendentsBridge)
                    .FirstOrDefaultAsync(u => u.Id == dto.ParentEntityId);
                if (parent == null)
                    throw new BadHttpRequestException(
                        "Parent University Entity with that ID does not exist"
                    );

                var ids = parent.DescendentsBridge.Select(x => x.AncestorId).ToList();

                foreach (var ancestor in parent.DescendentsBridge)
                {
                    var ancBridgeItem = new UniversityEntityBridge()
                    {
                        DescendentId = newEntity.Id,
                        AncestorId = ancestor.AncestorId,
                        NumLevels = ancestor.NumLevels + 1,
                    };
                    _context.UniversityEntityBridges.Add(ancBridgeItem);
                }
            }

            var bridgeItem = new UniversityEntityBridge()
            {
                DescendentId = newEntity.Id,
                AncestorId = newEntity.Id,
                NumLevels = 0,
            };
            _context.UniversityEntityBridges.Add(bridgeItem);
            await _context.SaveChangesAsync();

            return newEntity;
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
            var existing = await _context
                .UniversityEntities.Include(x => x.AncestorsBridge)
                .ThenInclude(x => x.Descendent)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null)
                throw new BadHttpRequestException("University Entity with this ID does not exist");

            var ids = existing.AncestorsBridge.Select(x => x.DescendentId).ToList();

            return await _context.UniversityEntities.Where(u => ids.Contains(u.Id)).ToListAsync();
        }
    }
}
