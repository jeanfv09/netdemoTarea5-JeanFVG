using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using netdemoTarea5_JFVG.Data;
using netdemoTarea5_JFVG.Models;

namespace netdemoTarea5_JFVG.Controllers
{
    public class PlantasController : Controller
    {
        private readonly AppDbContext _context;
        public PlantasController(AppDbContext context) => _context = context;

        // GET: /Plantas
        public async Task<IActionResult> Index()
        {
            var lista = await _context.plantas
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();
            return View(lista);
        }

        // GET: /Plantas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var planta = await _context.plantas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (planta == null) return NotFound();
            return View(planta);
        }
    }
}
