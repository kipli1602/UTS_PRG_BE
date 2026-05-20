using Microsoft.Data.SqlClient;
using System.Data;
using FindItAPI.Models;
using FindItAPI.DTOs;

namespace FindItAPI.Data
{
    public class DatabaseContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DatabaseContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

     
        public async Task<IEnumerable<Laporan>> GetAllLaporanAsync()
        {
            var laporanList = new List<Laporan>();
            var query = "SELECT * FROM laporan_barang ORDER BY tanggal_laporan DESC";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                laporanList.Add(MapToLaporan(reader));
            }

            return laporanList;
        }

     
        public async Task<Laporan?> GetLaporanByIdAsync(int id)
        {
            var query = "SELECT * FROM laporan_barang WHERE id = @Id";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapToLaporan(reader);
            }

            return null;
        }

        
        public async Task<IEnumerable<Laporan>> SearchLaporanAsync(string keyword)
        {
            var laporanList = new List<Laporan>();
            var query = "EXEC sp_SearchLaporanByNamaBarang @SearchKeyword";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SearchKeyword", keyword);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                laporanList.Add(MapToLaporan(reader));
            }

            return laporanList;
        }

       
        public async Task<int> CreateLaporanAsync(CreateLaporanDto dto)
        {
            var query = @"
                INSERT INTO laporan_barang (nama_pelapor, nama_barang, kategori_barang, lokasi, status_barang, deskripsi, foto_base64, tanggal_laporan)
                VALUES (@NamaPelapor, @NamaBarang, @KategoriBarang, @Lokasi, @Status, @Deskripsi, @FotoBase64, @TanggalLaporan);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NamaPelapor", dto.NamaPelapor);
            command.Parameters.AddWithValue("@NamaBarang", dto.NamaBarang);
            command.Parameters.AddWithValue("@KategoriBarang", dto.KategoriBarang);
            command.Parameters.AddWithValue("@Lokasi", dto.Lokasi);
            command.Parameters.AddWithValue("@Status", dto.Status);
            command.Parameters.AddWithValue("@Deskripsi", dto.Deskripsi);
            command.Parameters.AddWithValue("@FotoBase64", (object?)dto.FotoBase64 ?? DBNull.Value);
            command.Parameters.AddWithValue("@TanggalLaporan", DateTime.Now);

            await connection.OpenAsync();
            var newId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(newId);
        }

        
        public async Task<bool> UpdateLaporanAsync(int id, UpdateLaporanDto dto)
        {
            var updates = new List<string>();
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(dto.Status))
            {
                updates.Add("status_barang = @Status");
                parameters.Add(new SqlParameter("@Status", dto.Status));
            }

            if (!string.IsNullOrEmpty(dto.Lokasi))
            {
                updates.Add("lokasi = @Lokasi");
                parameters.Add(new SqlParameter("@Lokasi", dto.Lokasi));
            }

            if (!string.IsNullOrEmpty(dto.Deskripsi))
            {
                updates.Add("deskripsi = @Deskripsi");
                parameters.Add(new SqlParameter("@Deskripsi", dto.Deskripsi));
            }

            if (!updates.Any())
                return false;

            var query = $"UPDATE laporan_barang SET {string.Join(", ", updates)} WHERE id = @Id";
            parameters.Add(new SqlParameter("@Id", id));

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters.ToArray());

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

       
        public async Task<bool> DeleteLaporanAsync(int id)
        {
            var query = "DELETE FROM laporan_barang WHERE id = @Id";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

   
        public async Task<object> GetSummaryAsync()
        {
            var query = "SELECT * FROM vw_LaporanSummary";
            var summary = new List<object>();

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                summary.Add(new
                {
                    Status = reader.GetString(0),
                    JumlahLaporan = reader.GetInt32(1),
                    LaporanHariIni = reader.GetInt32(2)
                });
            }

            return summary;
        }

      
        private Laporan MapToLaporan(SqlDataReader reader)
        {
            return new Laporan
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                NamaPelapor = reader.GetString(reader.GetOrdinal("nama_pelapor")),
                NamaBarang = reader.GetString(reader.GetOrdinal("nama_barang")),
                KategoriBarang = reader.GetString(reader.GetOrdinal("kategori_barang")),
                Lokasi = reader.GetString(reader.GetOrdinal("lokasi")),
                Status = reader.GetString(reader.GetOrdinal("status_barang")),
                Deskripsi = reader.GetString(reader.GetOrdinal("deskripsi")),
                FotoBase64 = reader.IsDBNull(reader.GetOrdinal("foto_base64")) ? null : reader.GetString(reader.GetOrdinal("foto_base64")),
                TanggalLaporan = reader.GetDateTime(reader.GetOrdinal("tanggal_laporan"))
            };
        }
    }
}