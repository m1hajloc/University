using Neo4j.Driver;

namespace UniversityGraphDatabase.Interfaces
{
    public interface INeo4jService
    {
        IDriver Driver { get; }
        IAsyncSession GetSession(AccessMode mode = AccessMode.Write);
    }
}
