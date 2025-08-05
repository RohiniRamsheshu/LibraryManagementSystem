using Dapper;
using Library.Development.Models;
using Library.Development.Repositories.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Library.Development.Repositories.Implementation
{
    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString;

        public BookRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<Book>(
                    "spGetAvailableBooks", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<Book>(
                    "spGetAllBooks", commandType: CommandType.StoredProcedure);
            }
        }
    }

}
