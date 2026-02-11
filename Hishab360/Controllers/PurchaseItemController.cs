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
    public class PurchaseItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int totalItem = await _context.PurchaseItem.CountAsync();
            ViewBag.totalItem = totalItem;

            return View(await _context.PurchaseItem.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PurchaseItem_Entity item)
        {
            if (item.item_id > 0)
            {
                _context.PurchaseItem.Update(item);
            }
            else
            {
                _context.PurchaseItem.Add(item);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var item = await _context.PurchaseItem.FindAsync(id);
            if (item != null)
            {
                _context.PurchaseItem.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.PurchaseItem.FirstOrDefaultAsync(m => m.item_id == id);
            if (item == null) return NotFound();

            return View(item);
        }
    }

}

