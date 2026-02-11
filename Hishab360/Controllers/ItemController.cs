/* Automatic Genareted Controller by Istiak AI */
using Hishab360.DAL.Interface;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int totalItem = 0;
            int totalCount = 0;
            ViewBag.totalItem = totalItem;
            ViewBag.totalCount = totalCount;
            ViewData["store"] = new SelectList(_context.Store.OrderByDescending(o => o.id).ToList(), "id", "store_name");
            return View(await _context.Item?.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Item_Entity item)
        {
            ViewData["store"] = new SelectList(_context.Store.OrderByDescending(o => o.id).ToList(), "id", "store_name");
            if (item.id > 0)
            {
                _context.Item.Update(item);
            }
            else
            {
                _context.Item.Add(item);
            }

            await _context.SaveChangesAsync();
            var items = await _context.Item.ToListAsync();
            return RedirectToAction("Index");
        }
        public IActionResult Create()
        {
            return View();
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            var Item = await _context.Item.FindAsync(id);
            _context.Item.Remove(Item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemExists(int id)
        {
            return _context.Item.Any(e => e.id == id);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var item = await _context.Item
                .Include(p => p.Store)
                .FirstOrDefaultAsync(m => m.id == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

    }
}
