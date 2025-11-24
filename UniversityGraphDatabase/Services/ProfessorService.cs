using Microsoft.EntityFrameworkCore;
using Neo4j.Driver;
using UniversityGraphDatabase.Interfaces;
using UniversityGraphDatabase.Models;

namespace UniversityGraphDatabase.Services
{
    public class ProfessorService
    {
        private readonly INeo4jService _neo4j;

        public ProfessorService(INeo4jService neo4j)
        {
            _neo4j = neo4j;
        }

        public async Task<IEnumerable<Professor>> GetAllAsync()
        {
            var session = _neo4j.GetSession();

            try
            {
                var result = await session.RunAsync(
                    "MATCH (professor:PROFESSOR) RETURN id(professor) AS id, professor"
                );

                var professors = await result.ToListAsync(record =>
                {
                    var node = record["professor"].As<INode>();

                    return new Professor
                    {
                        Id = record["id"].As<long>(),
                        FirstName = node.Properties.ContainsKey("firstName")
                            ? node.Properties["firstName"].As<string>()
                            : "",
                        LastName = node.Properties.ContainsKey("lastName")
                            ? node.Properties["lastName"].As<string>()
                            : "",
                    };
                });

                return professors;
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<Professor?> GetByIdAsync(long id)
        {
            var session = _neo4j.GetSession();
            try
            {
                var cursor = await session.RunAsync(
                    @"
            MATCH (professor:PROFESSOR)
            WHERE id(professor) = $id
            RETURN id(professor) AS id, professor
        ",
                    new { id }
                );

                var record = await cursor.FetchAsync() ? cursor.Current : null;
                if (record == null)
                    return null;

                var node = record["professor"].As<INode>();

                return new Professor
                {
                    Id = record["id"].As<long>(),
                    FirstName = node.Properties.ContainsKey("firstName")
                        ? node.Properties["firstName"].As<string>()
                        : "",
                    LastName = node.Properties.ContainsKey("lastName")
                        ? node.Properties["lastName"].As<string>()
                        : "",
                };
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<Professor> AddAsync(ProfessorCreateDTO dto)
        {
            var session = _neo4j.GetSession();
            try
            {
                IResultCursor cursor;

                cursor = await session.RunAsync(
                    @"
                MATCH (parent:UNIVERSITY_ENTITY)
                WHERE id(parent) = $parentId
                CREATE (parent)<-[:WORKS_AT]-(professor:PROFESSOR {
                    firstName: $firstName,
                    lastName: $lastName
                })
                RETURN id(professor) AS id, professor
            ",
                    new
                    {
                        parentId = dto.ParentUniversityEntityId,
                        firstName = dto.FirstName,
                        lastName = dto.LastName,
                    }
                );

                var record = await cursor.FetchAsync() ? cursor.Current : null;
                if (record == null)
                    throw new Exception("Failed to create university entity.");

                var node = record["professor"].As<INode>();
                return new Professor
                {
                    Id = record["id"].As<long>(),
                    FirstName = node.Properties["firstName"].As<string>(),
                    LastName = node.Properties["lastName"].As<string>(),
                };
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task UpdateAsync(ProfessorUpdateDTO dto)
        {
            var session = _neo4j.GetSession();

            try
            {
                await session.RunAsync(
                    @"
            MATCH (u:PROFESSOR)
            WHERE id(u) = $id
            SET u.firstName = $firstName
            SET u.lastName = $lastName

            WITH u
            OPTIONAL MATCH (u)-[old:WORKS_AT]->(:UNIVERSITY_ENTITY)
            DELETE old

            WITH u
            MATCH (p:UNIVERSITY_ENTITY)
            WHERE id(p) = $parentEntityId
            CREATE (u)-[:WORKS_AT]->(p)
            ",
                    new
                    {
                        id = dto.Id,
                        firstName = dto.FirstName,
                        lastName = dto.LastName,
                        parentEntityId = dto.ParentUniversityEntityId,
                    }
                );
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task DeleteAsync(long id)
        {
            var session = _neo4j.GetSession();

            try
            {
                await session.RunAsync(
                    @"MATCH (professor)
              WHERE id(professor) = $id
              DETACH DELETE professor;",
                    new { id }
                );
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<List<Professor>> GetAllProfessorsUnderEntityAsync(long id)
        {
            var session = _neo4j.GetSession();

            try
            {
                var result = await session.RunAsync(
                    @"
            MATCH (root:UNIVERSITY_ENTITY)
WHERE id(root) = $id
MATCH (root)-[:HAS_CHILD*0..]->(entity)
MATCH (p:PROFESSOR)-[:WORKS_AT]->(entity)
RETURN DISTINCT p, id(p) AS professorId;",
                    new { id }
                );

                var professors = await result.ToListAsync(record =>
                {
                    var node = record["p"].As<INode>();
                    return new Professor
                    {
                        Id = record["professorId"].As<long>(),
                        FirstName = node.Properties.TryGetValue("firstName", out var v)
                            ? v.As<string>()
                            : "",
                        LastName = node.Properties.TryGetValue("lastName", out var l)
                            ? l.As<string>()
                            : "",
                    };
                });

                return professors;
            }
            finally
            {
                await session.CloseAsync();
            }
        }
    }
}
