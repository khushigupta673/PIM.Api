using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _db; 
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(IDbConnectionFactory db, ILogger<UserRepository> logger)
        {
            _db = db;
            _logger = logger;
        }
      

        public async Task<User?> GetByEmailAsync(string email)
        {


            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.RoleId, u.IsActive, u.CreatedAt,
                       r.Name AS RoleName
                FROM Userss u
                INNER JOIN Roles r ON r.RoleId = u.RoleId
                WHERE u.Email = @Email;", conn);

                cmd.Parameters.AddWithValue("@Email", email);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync()) return null;

                return new User
                {
                    UserId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    RoleId = reader.GetInt32(4),
                    IsActive = reader.GetBoolean(5),
                    CreatedAt = reader.GetDateTime(6),
                    RoleName = reader.GetString(7)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error in GetByEmailAsync for email {Email}", email);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetByEmailAsync for email {Email}", email);
                throw;
            }


        }
    }
}
