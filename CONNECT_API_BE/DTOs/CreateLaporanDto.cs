using System.ComponentModel.DataAnnotations;

namespace FindItAPI.DTOs
{
    public class CreateLaporanDto
    {
        [Required(ErrorMessage = "Nama pelapor wajib diisi")]
        [MaxLength(100)]
        public string NamaPelapor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama barang wajib diisi")]
        [MinLength(3, ErrorMessage = "Nama barang minimal 3 karakter")]
        [MaxLength(100)]
        public string NamaBarang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori barang wajib diisi")]
        [MaxLength(50)]
        public string KategoriBarang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lokasi wajib diisi")]
        [MaxLength(200)]
        public string Lokasi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status barang wajib diisi")]
        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi")]
        [MinLength(20, ErrorMessage = "Deskripsi minimal 20 karakter")]
        [MaxLength(500)]
        public string Deskripsi { get; set; } = string.Empty;

        public string? FotoBase64 { get; set; }
    }

    public class UpdateLaporanDto
    {
        public string? Status { get; set; }
        public string? Lokasi { get; set; }
        public string? Deskripsi { get; set; }
    }

    public class SearchLaporanDto
    {
        public string? Keyword { get; set; }
        public string? Status { get; set; }
        public string? Kategori { get; set; }
        public DateTime? TanggalMulai { get; set; }
        public DateTime? TanggalSelesai { get; set; }
    }
}