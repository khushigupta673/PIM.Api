using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class DigitalAssetRepository : IDigitalAssetRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<DigitalAssetRepository> _logger;

        public DigitalAssetRepository(IDbConnectionFactory db, ILogger<DigitalAssetRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<int> CreateAsync(DigitalAsset asset)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                INSERT INTO DigitalAssets (FileName, FileUrl, FileType, MimeType, FileSizeKB, CreatedAt)
                OUTPUT INSERTED.AssetId
                VALUES (@FileName, @FileUrl, @FileType, @MimeType, @FileSizeKB, SYSUTCDATETIME());", conn);

                cmd.Parameters.AddWithValue("@FileName", asset.FileName);
                cmd.Parameters.AddWithValue("@FileUrl", asset.FileUrl);
                cmd.Parameters.AddWithValue("@FileType", asset.FileType);
                cmd.Parameters.AddWithValue("@MimeType", (object?)asset.MimeType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FileSizeKB", (object?)asset.FileSizeKB ?? DBNull.Value);

                await conn.OpenAsync();
                return (int)await cmd.ExecuteScalarAsync();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while creating digital asset {FileName}", asset.FileName);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand("DELETE FROM DigitalAssets WHERE AssetId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting digital asset {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<DigitalAsset>> GetAllAsync()
        {
            var list = new List<DigitalAsset>();
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT AssetId, FileName, FileUrl, FileType, MimeType, FileSizeKB, CreatedAt
                FROM DigitalAssets
                ORDER BY CreatedAt DESC;", conn);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                while (await r.ReadAsync())
                {
                    list.Add(new DigitalAsset
                    {
                        AssetId = r.GetInt32(0),
                        FileName = r.GetString(1),
                        FileUrl = r.GetString(2),
                        FileType = r.GetString(3),
                        MimeType = r.IsDBNull(4) ? null : r.GetString(4),
                        FileSizeKB = r.IsDBNull(5) ? null : r.GetInt32(5),
                        CreatedAt = r.GetDateTime(6)
                    });
                }

                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching digital assets");
                throw;
            }
        }

        public async Task<DigitalAsset?> GetByIdAsync(int id)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT AssetId, FileName, FileUrl, FileType, MimeType, FileSizeKB, CreatedAt
                FROM DigitalAssets
                WHERE AssetId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                if (!await r.ReadAsync()) return null;

                return new DigitalAsset
                {
                    AssetId = r.GetInt32(0),
                    FileName = r.GetString(1),
                    FileUrl = r.GetString(2),
                    FileType = r.GetString(3),
                    MimeType = r.IsDBNull(4) ? null : r.GetString(4),
                    FileSizeKB = r.IsDBNull(5) ? null : r.GetInt32(5),
                    CreatedAt = r.GetDateTime(6)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching digital asset {Id}", id);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(DigitalAsset asset)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                UPDATE DigitalAssets
                SET FileName = @FileName,
                    FileUrl = @FileUrl,
                    FileType = @FileType,
                    MimeType = @MimeType,
                    FileSizeKB = @FileSizeKB
                WHERE AssetId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", asset.AssetId);
                cmd.Parameters.AddWithValue("@FileName", asset.FileName);
                cmd.Parameters.AddWithValue("@FileUrl", asset.FileUrl);
                cmd.Parameters.AddWithValue("@FileType", asset.FileType);
                cmd.Parameters.AddWithValue("@MimeType", (object?)asset.MimeType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FileSizeKB", (object?)asset.FileSizeKB ?? DBNull.Value);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while updating digital asset {Id}", asset.AssetId);
                throw;
            }
        }
    }
}
