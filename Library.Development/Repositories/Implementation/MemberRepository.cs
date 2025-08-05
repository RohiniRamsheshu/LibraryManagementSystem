using Dapper;
using Library.Development.Models;
using Library.Development.Repositories.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Library.Development.Repositories.Implementation
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connectionString;

        public MemberRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT MemberId, Name, Email FROM Members";
                return await connection.QueryAsync<Member>(sql);
            }
        }

        public async Task<Member> GetMemberByIdAsync(int memberId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT MemberId, Name, Email FROM Members WHERE MemberId = @MemberId";
                return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { MemberId = memberId });
            }
        }

        public async Task<bool> AddMemberAsync(Member member)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Members (Name, Email) VALUES (@Name, @Email)";
                var affected = await connection.ExecuteAsync(sql, member);
                return affected > 0;
            }
        }
    }
}
