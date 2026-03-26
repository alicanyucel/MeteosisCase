using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SehirService.Data;
using SehirService.Models;

namespace SehirService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SehirController : ControllerBase
    {
        private readonly SehirContext _context;
        public SehirController(SehirContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.Sehirs.Select(s => new { s.Id, s.Name }).ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var s = await _context.Sehirs.FindAsync(id);
            if (s == null) return NotFound();
            var values = s.ToArray();
            if (values.Length == 0) return Ok(new { s.Id, s.Name, values = Array.Empty<double>(), stats = new { } });

            var max = values.Max();
            var min = values.Min();
            var avg = values.Average();
            var std = Math.Sqrt(values.Select(v => Math.Pow(v - avg, 2)).Average());
            var count = values.Length;

            return Ok(new
            {
                s.Id,
                s.Name,
                values,
                stats = new { max, min, avg, std, count }
            });
        }
    }
}