using Microsoft.AspNetCore.Mvc;
using FindItAPI.Data;
using FindItAPI.DTOs;
using FindItAPI.Models;

namespace FindItAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaporanController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public LaporanController(DatabaseContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Laporan>>> GetAll()
        {
            try
            {
                var laporan = await _context.GetAllLaporanAsync();
                return Ok(new
                {
                    success = true,
                    data = laporan,
                    total = laporan.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Terjadi kesalahan server",
                    error = ex.Message
                });
            }
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Laporan>> GetById(int id)
        {
            try
            {
                var laporan = await _context.GetLaporanByIdAsync(id);

                if (laporan == null)
                    return NotFound(new
                    {
                        success = false,
                        message = $"Laporan dengan ID {id} tidak ditemukan"
                    });

                return Ok(new { success = true, data = laporan });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Terjadi kesalahan server",
                    error = ex.Message
                });
            }
        }

        
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Laporan>>> Search([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Keyword pencarian tidak boleh kosong"
                    });
                }

                var results = await _context.SearchLaporanAsync(keyword);
                return Ok(new
                {
                    success = true,
                    data = results,
                    total = results.Count(),
                    keyword = keyword
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Terjadi kesalahan server",
                    error = ex.Message
                });
            }
        }

       
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateLaporanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Validasi gagal",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });

            try
            {
                
                if (dto.NamaBarang.Length < 3)
                    return BadRequest(new { success = false, message = "Nama barang minimal 3 karakter" });

                if (dto.Deskripsi.Length < 20)
                    return BadRequest(new { success = false, message = "Deskripsi minimal 20 karakter" });

                var id = await _context.CreateLaporanAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Laporan berhasil ditambahkan",
                    id = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Gagal menyimpan laporan",
                    error = ex.Message
                });
            }
        }

        
    }
}