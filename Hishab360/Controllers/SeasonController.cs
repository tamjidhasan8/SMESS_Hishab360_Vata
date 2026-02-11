/* Automatic Genareted Controller by Istiak AI */
using System.Linq;
using System.Threading.Tasks;
using Hishab360.DAL.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;
using Microsoft.AspNetCore.Authorization;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class SeasonController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeasonController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int totalSeason = await _context.Season.CountAsync();
            ViewBag.totalSeason = totalSeason;

            return View(await _context.Season.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Season_Entity season)
        {
            if (season.season_id > 0)
            {
                _context.Season.Update(season);
            }
            else
            {
                _context.Season.Add(season);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var season = await _context.Season.FindAsync(id);
            _context.Season.Remove(season);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var season = await _context.Season.FirstOrDefaultAsync(m => m.season_id == id);
            if (season == null) return NotFound();

            return View(season);
        }
    }

}

