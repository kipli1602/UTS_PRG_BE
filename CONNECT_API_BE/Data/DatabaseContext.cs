using Microsoft.Data.SqlClient;
using System.Data;
using LaporanAPI.Models;
using LaporanAPI.DTOs;

namespace LaporanAPI.Data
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
            var query = "SELECT * FROM laporan_kendala ORDER BY id DESC";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                laporanList.Add(new Laporan
                {
                    Id = reader.GetInt32(0),
                    NamaPelapor = reader.GetString(1),
                    IdKereta = reader.GetString(2),
                    KategoriKendala = reader.GetString(3),
                    Deskripsi = reader.GetString(4)
                });
            }

            return laporanList;
        }

      
        public async Task<Laporan?> GetLaporanByIdAsync(int id)
        {
            var query = "SELECT * FROM laporan_kendala WHERE id = @Id";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Laporan
                {
                    Id = reader.GetInt32(0),
                    NamaPelapor = reader.GetString(1),
                    IdKereta = reader.GetString(2),
                    KategoriKendala = reader.GetString(3),
                    Deskripsi = reader.GetString(4)
                };
            }

            return null;
        }

        
        public async Task<int> CreateLaporanAsync(CreateLaporanDto dto)
        {
            var query = @"
                INSERT INTO laporan_kendala (nama_pelapor, id_kereta, kategori_kendala, deskripsi)
                VALUES (@NamaPelapor, @IdKereta, @KategoriKendala, @Deskripsi);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NamaPelapor", dto.NamaPelapor);
            command.Parameters.AddWithValue("@IdKereta", dto.IdKereta);
            command.Parameters.AddWithValue("@KategoriKendala", dto.KategoriKendala);
            command.Parameters.AddWithValue("@Deskripsi", dto.Deskripsi);

            await connection.OpenAsync();
            var newId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(newId);
        }

      
        
    }
}