using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using CheckApp.Model;
namespace CheckApp.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");

        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }


        public async Task CreateUsersTableIfNotExistsAsync()
        {
            var sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100),
                    Email NVARCHAR(100)
                );
            ";

            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql);
        }
         // Example: Fetch all users
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            using var connection = CreateConnection();
            var sql = "SELECT * FROM Users";
            return await connection.QueryAsync<User>(sql);
        }

        // Example: Add a new user
        public async Task<int> AddUserAsync(User user)
        {
            using var connection = CreateConnection();
            var sql = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";
            return await connection.ExecuteAsync(sql, user);
        }

        // Example: Get user by ID
        public async Task<User?> GetUserByIdAsync(int id)
        {
            using var connection = CreateConnection();
            var sql = "SELECT * FROM Users WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }
    }
}