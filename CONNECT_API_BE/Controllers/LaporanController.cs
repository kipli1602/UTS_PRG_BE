using Microsoft.AspNetCore.Mvc;
using LaporanAPI.Data;
using LaporanAPI.DTOs;
using LaporanAPI.Models;

namespace LaporanAPI.Controllers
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
                return Ok(laporan);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Terjadi kesalahan server", error = ex.Message });
            }
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Laporan>> GetById(int id)
        {
            try
            {
                var laporan = await _context.GetLaporanByIdAsync(id);

                if (laporan == null)
                    return NotFound(new { message = $"Laporan dengan ID {id} tidak ditemukan" });

                return Ok(laporan);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Terjadi kesalahan server", error = ex.Message });
            }
        }

        
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateLaporanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var id = await _context.CreateLaporanAsync(dto);
                return Ok(new
                {
                    message = "Laporan berhasil ditambahkan",
                    id = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Gagal menyimpan laporan", error = ex.Message });
            }
        }

        
        
    }
}