using System.ComponentModel.DataAnnotations;

namespace FindItAPI.Models
{
    public class Laporan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama pelapor wajib diisi")]
        [MaxLength(100, ErrorMessage = "Nama pelapor maksimal 100 karakter")]
        public string NamaPelapor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama barang wajib diisi")]
        [MinLength(3, ErrorMessage = "Nama barang minimal 3 karakter")]
        [MaxLength(100, ErrorMessage = "Nama barang maksimal 100 karakter")]
        public string NamaBarang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori barang wajib diisi")]
        [MaxLength(50)]
        public string KategoriBarang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lokasi wajib diisi")]
        [MaxLength(200, ErrorMessage = "Lokasi maksimal 200 karakter")]
        public string Lokasi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status barang wajib diisi")]
        [RegularExpression("^(Hilang|Ditemukan)$", ErrorMessage = "Status harus 'Hilang' atau 'Ditemukan'")]
        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi")]
        [MinLength(20, ErrorMessage = "Deskripsi minimal 20 karakter")]
        [MaxLength(500, ErrorMessage = "Deskripsi maksimal 500 karakter")]
        public string Deskripsi { get; set; } = string.Empty;

        public string? FotoBase64 { get; set; }

        public DateTime TanggalLaporan { get; set; }
    }
}