using Library.Development.Models;
using Library.Development.Repositories.Interface;
using System.Data;


using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Library.Development.Repositories.Implementation
{
    public class RentalRepository : IRentalRepository
    {
        private readonly string _connectionString;

        public RentalRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> RentBookAsync(int bookId, int memberId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var rows = await connection.ExecuteAsync(
                    "spRentBook",
                    new { BookId = bookId, MemberId = memberId },
                    commandType: CommandType.StoredProcedure);

                return rows > 0;
            }
        }

        public async Task<string> ReturnBookAsync(int bookId, int memberId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = await connection.QueryFirstOrDefaultAsync<string>(
                    "spReturnBook",
                    new { BookId = bookId, MemberId = memberId },
                    commandType: CommandType.StoredProcedure
                );

                return result; // will be "Book returned successfully." or NULL
            }
        }


      

        public async Task<IEnumerable<BookRental>> GetRentalHistoryAsync(int memberId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<BookRental>(
                    "spGetMemberRentalHistory",
                    new { MemberId = memberId },
                    commandType: CommandType.StoredProcedure
                );
            }
        }

    }

}
