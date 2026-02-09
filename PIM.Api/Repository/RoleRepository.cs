using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDbConnectionFactory _db;
        private readonly ILogger<RoleRepository> _logger;
        public RoleRepository(IDbConnectionFactory db, ILogger<RoleRepository> logger)
        {
            _db = db;
            _logger = logger;
        }
        public async Task<IEnumerable<Role>> GetAllAsync()
        {

            var list = new List<Role>();
            using var conn = (SqlConnection)_db.CreateConnection();
            using var cmd = new SqlCommand("SELECT RoleId, Name, CreatedAt FROM Roles", conn);
            await conn.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                list.Add(new Role
                {
                    RoleId = r.GetInt32(0),
                    Name = r.GetString(1),
                    CreatedAt = r.GetDateTime(2)
                });
            }
            return list;
        }

    }
}

