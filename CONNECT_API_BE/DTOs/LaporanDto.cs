using System.ComponentModel.DataAnnotations;

namespace LaporanAPI.DTOs
{
    public class CreateLaporanDto
    {
        [Required(ErrorMessage = "Nama pelapor wajib diisi")]
        [MaxLength(100)]
        public string NamaPelapor { get; set; } = string.Empty;

        [Required(ErrorMessage = "ID Kereta wajib diisi")]
        [MaxLength(50)]
        public string IdKereta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori kendala wajib diisi")]
        [MaxLength(50)]
        public string KategoriKendala { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi")]
        [MaxLength(500)]
        public string Deskripsi { get; set; } = string.Empty;
    }

    public class LaporanResponseDto
    {
        public int Id { get; set; }
        public string NamaPelapor { get; set; } = string.Empty;
        public string IdKereta { get; set; } = string.Empty;
        public string KategoriKendala { get; set; } = string.Empty;
        public string Deskripsi { get; set; } = string.Empty;
    }

    public class DashboardStatsDto
    {
        public int Total { get; set; }
    }
}