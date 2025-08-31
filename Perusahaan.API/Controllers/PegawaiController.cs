using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using Perusahaan.API.Interfaces;
using Perusahaan.API.Models;

namespace Perusahaan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PegawaiController : ControllerBase
    {
        private readonly IPegawaiService _pegawaiService;

        public PegawaiController(IPegawaiService pegawaiService)
        {
            _pegawaiService = pegawaiService;
        }

        // GET: api/pegawai
        [HttpGet]
        public async Task<IActionResult> GetSemuaPegawai()
        {
            var pegawaiList = await _pegawaiService.GetSemuaPegawaiAsync();
            return Ok(pegawaiList);
        }

        // GET: api/pegawai/PEG-001
        [HttpGet("{kodePegawai}")]
        public async Task<IActionResult> GetPegawaiByKode(string kodePegawai)
        {
            var pegawai = await _pegawaiService.GetPegawaiByKodeAsync(kodePegawai);
            if (pegawai == null)
            {
                return NotFound();
            }
            return Ok(pegawai);
        }

        // POST: api/pegawai
        [HttpPost]
        public async Task<IActionResult> CreatePegawai([FromBody] Pegawai pegawai)
        {
            if (pegawai == null)
            {
                return BadRequest();
            }
            await _pegawaiService.CreatePegawaiAsync(pegawai);
            return CreatedAtAction(nameof(GetPegawaiByKode), new { kodePegawai = pegawai.KodePegawai }, pegawai);
        }

        // PUT: api/pegawai/PEG-001
        [HttpPut("{kodePegawai}")]
        public async Task<IActionResult> UpdatePegawai(string kodePegawai, [FromBody] Pegawai pegawai)
        {
            if (pegawai == null || kodePegawai != pegawai.KodePegawai)
            {
                return BadRequest();
            }

            var pegawaiToUpdate = await _pegawaiService.GetPegawaiByKodeAsync(kodePegawai);
            if (pegawaiToUpdate == null)
            {
                return NotFound();
            }

            await _pegawaiService.UpdatePegawaiAsync(pegawai);
            return NoContent(); // Success status for update
        }

        // DELETE: api/pegawai/PEG-001
        [HttpDelete("{kodePegawai}")]
        public async Task<IActionResult> DeletePegawai(string kodePegawai)
        {
            var pegawaiToDelete = await _pegawaiService.GetPegawaiByKodeAsync(kodePegawai);
            if (pegawaiToDelete == null)
            {
                return NotFound();
            }

            await _pegawaiService.DeletePegawaiAsync(kodePegawai);
            return NoContent(); // Success status for delete
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UpdateExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File not selected or is empty.");
            }

            var updatePegawaiList = new List<Pegawai>();

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];

                        var rowCount = worksheet.Dimension.End.Row; 
                        for (int row = 2; row <= rowCount; row++) 
                        {
                            // cek kalau semua kolom kosong -> skip row
                            if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Text) &&
                                string.IsNullOrWhiteSpace(worksheet.Cells[row, 2].Text) &&
                                string.IsNullOrWhiteSpace(worksheet.Cells[row, 3].Text) &&
                                string.IsNullOrWhiteSpace(worksheet.Cells[row, 4].Text) &&
                                string.IsNullOrWhiteSpace(worksheet.Cells[row, 5].Text) &&
                                string.IsNullOrWhiteSpace(worksheet.Cells[row, 6].Text))
                            {
                                continue; // skip baris kosong
                            }

                            var pegawai = new Pegawai
                            {
                                KodePegawai = worksheet.Cells[row, 1].Text?.Trim(),
                                NamaPegawai = worksheet.Cells[row, 2].Text?.Trim(),
                                KodeCabang = worksheet.Cells[row, 3].Text?.Trim(),
                                KodeJabatan = worksheet.Cells[row, 4].Text?.Trim(),
                                TanggalMulaiKontrak = ParseDate(worksheet.Cells[row, 5].Text),
                                TanggalHabisKontrak = ParseDate(worksheet.Cells[row, 6].Text)
                            };

                            updatePegawaiList.Add(pegawai);
                        }
                    }
                }

                foreach (var pegawai in updatePegawaiList)
                {
                    await _pegawaiService.UpdatePegawaiAsync(pegawai);
                }

                return Ok(new { message = $"Successfully updated {updatePegawaiList.Count} employees." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }

        }

        private DateTime? ParseDate(string input)
        {
            if (DateTime.TryParse(input, out var date))
            {
                return date;
            }
            return null; 
        }


    }

}