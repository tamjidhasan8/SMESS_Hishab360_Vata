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
    public class StoreWiseItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StoreWiseItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["store"] = new SelectList(_context.Store.OrderBy(o => o.id).ToList(), "store_id", "location");
            ViewData["item"] = new SelectList(_context.Item.OrderBy(o => o.id).ToList(), "id", "name");

            var data = await _context.StoreWiseItems
                .Include(s => s.Store)
                .Include(s => s.Item)
                .ToListAsync();

            int totalRecords = data.Count;
            decimal totalStock = data.Sum(s => s.stock_quantity);

            ViewBag.totalRecords = totalRecords;
            ViewBag.totalStock = totalStock;

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(StoreWiseItems_Entity swi)
        {
            if (swi.store_wise_item_id > 0)
            {
                _context.StoreWiseItems.Update(swi);
            }
            else
            {
                _context.StoreWiseItems.Add(swi);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var swi = await _context.StoreWiseItems.FindAsync(id);
            if (swi != null)
            {
                _context.StoreWiseItems.Remove(swi);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var swi = await _context.StoreWiseItems
                .Include(s => s.Store)
                .Include(s => s.Item)
                .FirstOrDefaultAsync(m => m.store_wise_item_id == id);

            if (swi == null) return NotFound();

            return View(swi);
        }
    }

}

