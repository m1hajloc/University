using Microsoft.EntityFrameworkCore;
using UniversityAdjacencyList.Models;
using UniversityMultiTable.Context;

namespace UniversityAdjacencyList.Services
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
            if (root == null)
                return new List<Professor>();

            var result = new List<Professor>();
            CollectProfessorsRecursively(root, result);
            return result;
        }

        private void CollectProfessorsRecursively(UniversityEntity entity, List<Professor> list)
        {
            list.AddRange(entity.Professors);

            foreach (var child in entity.Children)
                CollectProfessorsRecursively(child, list);
        }

        public async Task<List<Professor>> GetByUniversityEntityIdThroughSQLFullAsync(int id)
        {
            var sql =
                @"
        WITH RecursiveEntities AS (
            SELECT Id, ParentId
            FROM UniversityEntity
            WHERE Id = {0}
            UNION ALL
            SELECT e.Id, e.ParentId
            FROM UniversityEntity e
            INNER JOIN RecursiveEntities r ON e.ParentId = r.Id
        )
        SELECT p.*
        FROM Professor p
        INNER JOIN RecursiveEntities r ON p.ParentEntityId = r.Id;
    ";

            return await _context.Professors.FromSqlRaw(sql, id).ToListAsync();
        }
    }
}
