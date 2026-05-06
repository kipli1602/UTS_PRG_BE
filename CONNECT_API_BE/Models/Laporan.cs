using System.ComponentModel.DataAnnotations;

namespace LaporanAPI.Models
{
    public class Laporan
    {
        public int Id { get; set; }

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
}