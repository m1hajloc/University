using Microsoft.Extensions.Configuration;
using Neo4j.Driver;
using UniversityGraphDatabase.Interfaces;

namespace UniversityGraphDatabase.Services
{
    public class Neo4jService : INeo4jService, IAsyncDisposable
    {
        private readonly string _databaseName;
        public IDriver Driver { get; }

        public Neo4jService(IConfiguration config)
        {
            var uri = config["Neo4j:Uri"];
            var username = config["Neo4j:Username"];
            var password = config["Neo4j:Password"];
            _databaseName = config["Neo4j:Database"];

            Driver = GraphDatabase.Driver(uri, AuthTokens.Basic(username, password));
        }

        public IAsyncSession GetSession(AccessMode mode = AccessMode.Write)
        {
            return Driver.AsyncSession(o =>
            {
                o.WithDefaultAccessMode(mode);
                o.WithDatabase(_databaseName);
            });
        }

        public async ValueTask DisposeAsync()
        {
            await Driver.CloseAsync();
            await Driver.DisposeAsync();
        }
    }
}
