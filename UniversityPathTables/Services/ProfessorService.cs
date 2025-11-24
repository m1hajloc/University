using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UniversityPathTables.Context;
using UniversityPathTables.Models;

namespace UniversityPathTables.Services
{
    public class ProfessorService
    {
        private readonly UniversityContext _context;
        UniversityEntityService universityEntityService;

        public ProfessorService(
            UniversityContext context,
            UniversityEntityService universityEntityService
        )
        {
            _context = context;
            this.universityEntityService = universityEntityService;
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
                ParentUniversityEntityId = dto.ParentUniversityEntityId,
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
            existing.ParentUniversityEntityId = dto.ParentUniversityEntityId;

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

        public async Task<List<Professor>> GetAllProfessorsUnderEntityAsync(int id)
        {
            var root = await universityEntityService.GetByIdFullAsync(id);
            if (root.IsNullOrEmpty())
                return new List<Professor>();

            var ids = root.Select(x => x.Id).ToList();

            var professors = await _context
                .Professors.Where(u => ids.Contains(u.ParentUniversityEntityId))
                .ToListAsync();

            return professors;
        }

        public async Task<List<Professor>> GetByUniversityEntityIdThroughSQLFullAsync(int id)
        {
            var entity = await this.universityEntityService.GetByIdAsync(id);
            var sql =
                @"
SELECT prof.id, prof.firstName, prof.lastName, prof.parentEntityId
FROM Professor prof
INNER JOIN UniversityEntity ue ON prof.parentEntityId = ue.id
WHERE ue.fullPath LIKE '%' + @p0 + '/%' OR ue.fullPath LIKE '%' + @p0";

            return await _context.Professors.FromSqlRaw(sql, entity.FullPath).ToListAsync();
        }
    }
}
