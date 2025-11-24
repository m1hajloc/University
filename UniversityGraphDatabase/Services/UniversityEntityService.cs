using Microsoft.EntityFrameworkCore;
using Neo4j.Driver;
using UniversityGraphDatabase.Interfaces;
using UniversityGraphDatabase.Models;

namespace UniversityGraphDatabase.Services
{
    public class UniversityEntityService
    {
        private readonly INeo4jService _neo4j;

        public UniversityEntityService(INeo4jService neo4j)
        {
            _neo4j = neo4j;
        }

        public async Task<IEnumerable<UniversityEntity>> GetAllAsync()
        {
            var session = _neo4j.GetSession();

            try
            {
                var result = await session.RunAsync(
                    "MATCH (entity:UNIVERSITY_ENTITY) RETURN id(entity) AS id, entity"
                );

                var entities = await result.ToListAsync(record =>
                {
                    var node = record["entity"].As<INode>();

                    return new UniversityEntity
                    {
                        Id = record["id"].As<long>(), // Neo4j internal ID
                        Name = node.Properties.ContainsKey("name")
                            ? node.Properties["name"].As<string>()
                            : "",
                    };
                });

                return entities;
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<UniversityEntity?> GetByIdAsync(long id)
        {
            var session = _neo4j.GetSession();
            try
            {
                var cursor = await session.RunAsync(
                    @"
            MATCH (entity:UNIVERSITY_ENTITY)
            WHERE id(entity) = $id
            RETURN id(entity) AS id, entity
        ",
                    new { id }
                );

                var record = await cursor.FetchAsync() ? cursor.Current : null;
                if (record == null)
                    return null;

                var node = record["entity"].As<INode>();
                return new UniversityEntity
                {
                    Id = record["id"].As<long>(),
                    Name = node.Properties.GetValueOrDefault("name")?.As<string>() ?? "",
                };
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<UniversityEntity> AddAsync(CreateUniversityEntityDTO dto)
        {
            var session = _neo4j.GetSession();
            try
            {
                IResultCursor cursor;

                if (dto.ParentEntityId.HasValue)
                {
                    // Create a new node and connect it to its parent
                    cursor = await session.RunAsync(
                        @"
                MATCH (parent:UNIVERSITY_ENTITY)
                WHERE id(parent) = $parentId
                CREATE (parent)-[:HAS_CHILD]->(child:UNIVERSITY_ENTITY {
                    name: $name
                })
                RETURN id(child) AS id, child
            ",
                        new { parentId = dto.ParentEntityId.Value, name = dto.Name }
                    );
                }
                else
                {
                    // Root entity (no parent)
                    cursor = await session.RunAsync(
                        @"
                CREATE (child:UNIVERSITY_ENTITY {
                    name: $name,
                })
                RETURN id(child) AS id, child
            ",
                        new { name = dto.Name }
                    );
                }

                var record = await cursor.FetchAsync() ? cursor.Current : null;
                if (record == null)
                    throw new Exception("Failed to create university entity.");

                var node = record["child"].As<INode>();
                return new UniversityEntity
                {
                    Id = record["id"].As<long>(),
                    Name = node.Properties["name"].As<string>(),
                };
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task UpdateAsync(UpdateUniversityEntityDTO dto)
        {
            var session = _neo4j.GetSession();

            try
            {
                await session.RunAsync(
                    @"
            // Update main fields
            MATCH (u:UNIVERSITY_ENTITY)
            WHERE id(u) = $id
            SET u.name = $name

            // Remove any existing manager relation
            WITH u
            OPTIONAL MATCH (u)-[old:MANAGED_BY]->(:PROFESSOR)
            DELETE old

            // Create new relation if managerId provided
            WITH u
            MATCH (p:PROFESSOR)
            WHERE id(p) = $managerId
            CREATE (u)-[:MANAGED_BY]->(p)
            ",
                    new
                    {
                        id = dto.Id,
                        name = dto.Name,
                        managerId = dto.ManagerId,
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
                    @"MATCH (root)
              WHERE id(root) = $id
              OPTIONAL MATCH (root)-[:HAS_CHILD*]->(descendant)
              DETACH DELETE root, descendant;",
                    new { id }
                );
            }
            finally
            {
                await session.CloseAsync();
            }
        }

        public async Task<List<UniversityEntity>> GetByIdFullAsync(long id)
        {
            var session = _neo4j.GetSession();

            try
            {
                var result = await session.RunAsync(
                    @"MATCH (root)
WHERE id(root) = $id
OPTIONAL MATCH (root)-[:HAS_CHILD*0..]->(node)
RETURN DISTINCT node, id(node) AS nodeId;",
                    new { id = id }
                );

                var entities = await result.ToListAsync(record =>
                {
                    var node = record["node"].As<INode>();

                    return new UniversityEntity
                    {
                        Id = record["nodeId"].As<long>(), // Neo4j internal ID
                        Name = node.Properties.ContainsKey("name")
                            ? node.Properties["name"].As<string>()
                            : "",
                    };
                });

                return entities;
            }
            finally
            {
                await session.CloseAsync();
            }
        }
    }
}
