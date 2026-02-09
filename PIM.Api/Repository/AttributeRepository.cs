using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class AttributeRepository : IAttribuiteRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<AttributeRepository> _logger;

        public AttributeRepository(IDbConnectionFactory db, ILogger<AttributeRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<int> CreateAsync(Attributes a)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                INSERT INTO Attributes (Name, DataType, IsRequired)
                OUTPUT INSERTED.AttributeId
                VALUES (@Name, @DataType, @IsRequired);", conn);

                cmd.Parameters.AddWithValue("@Name", a.Name);
                cmd.Parameters.AddWithValue("@DataType", a.DataType);
                cmd.Parameters.AddWithValue("@IsRequired", a.IsRequired);

                await conn.OpenAsync();
                return (int)await cmd.ExecuteScalarAsync();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while creating attribute {Name}", a.Name);
                throw;
            }

        }

        

        public async Task<bool> DeleteAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand("DELETE FROM Attributes WHERE AttributeId = @Id;", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting attribute {Id}", id);
                throw;
            }

        }

        public async Task<IEnumerable<Attributes>> GetAllAsync()
        {

            var list = new List<Attributes>();
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT AttributeId, Name, DataType, IsRequired
                FROM Attributes
                ORDER BY AttributeId DESC;", conn);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                while (await r.ReadAsync())
                {
                    list.Add(new Attributes
                    {
                        AttributeId = r.GetInt32(0),
                        Name = r.GetString(1),
                        DataType = r.GetString(2),
                        IsRequired = r.GetBoolean(3)
                    });
                }
                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching attributes");
                throw;
            }

        }

        public async Task<Attributes?> GetByIdAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT AttributeId, Name, DataType, IsRequired
                FROM Attributes
                WHERE AttributeId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();
                if (!await r.ReadAsync()) return null;

                return new Attributes
                {
                    AttributeId = r.GetInt32(0),
                    Name = r.GetString(1),
                    DataType = r.GetString(2),
                    IsRequired = r.GetBoolean(3)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching attribute {Id}", id);
                throw;
            }

        }

        public async Task<bool> UpdateAsync(Attributes a)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                UPDATE Attributes
                SET Name = @Name, DataType = @DataType, IsRequired = @IsRequired
                WHERE AttributeId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", a.AttributeId);
                cmd.Parameters.AddWithValue("@Name", a.Name);
                cmd.Parameters.AddWithValue("@DataType", a.DataType);
                cmd.Parameters.AddWithValue("@IsRequired", a.IsRequired);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while updating attribute {Id}", a.AttributeId);
                throw;
            }

        }

      
    }
}
