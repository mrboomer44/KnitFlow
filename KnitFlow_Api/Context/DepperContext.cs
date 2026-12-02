using DotNetEnv;
using Npgsql;
using System.Data;

namespace KnitFlow_Api.Context
{
    public class DepperContext
    {
        private readonly string _connectionString;

        public DepperContext()
        {
            _connectionString = Env.GetString("CONNECTION_STRING");
        }

        public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
    }
}
