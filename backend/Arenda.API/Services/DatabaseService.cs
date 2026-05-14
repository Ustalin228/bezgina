using Arenda.DBeaver;
using Npgsql;
using System.Data;

namespace Arenda.API.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string DefaultConnection not found in appsettings.json");

            DataAccess = new DataDBeaver(_connectionString);
        }

        public string ConnectionString => _connectionString;

        public DataDBeaver DataAccess { get; }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<bool> TestConnectionAsync()
        {
            await using var connection = GetConnection();
            await connection.OpenAsync();
            return connection.State == ConnectionState.Open;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, object? parameters = null)
        {
            await using var connection = GetConnection();
            await connection.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, connection);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<DataTable> ExecuteQueryAsync(string sql)
        {
            await using var connection = GetConnection();
            await connection.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, connection);
            await using var reader = await cmd.ExecuteReaderAsync();

            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }
    }
}
