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
    public class MaterialUsageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaterialUsageController(ApplicationDbContext context)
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
            if (id == null) return RedirectToAction("Index");

            var items = await _context.StoreWiseItems
             .Where(m => m.purchase_item_id == id).Include(m => m.Store)
             .ToListAsync();

            if (items == null) return RedirectToAction("Index");

            return View(items);
        }

        //AddPayment
        public async Task<IActionResult> DailyUse(int id)
        {
            ViewData["store"] = new SelectList(_context.Store.OrderBy(s => s.id), "id", "store_name");
            var item = await _context.PurchaseItem.FirstOrDefaultAsync(e => e.item_id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DailyUse(int storeId, int itemId, decimal itemQuantity)
        {

            var item = await _context.PurchaseItem.FirstOrDefaultAsync(e => e.item_id == itemId);
            if (item == null) return RedirectToAction("Index");

            //update expense quantity and paid
            item.stock -= itemQuantity;
            _context.PurchaseItem.Update(item);
            await _context.SaveChangesAsync();

            //Minus stock from store wise item
            var storeWiseItems = new StoreWiseItems_Entity
            {
                purchase_item_id = itemId,
                store_id = storeId,
                stock_quantity = -itemQuantity,
                uom = item.uom,
                season_id = getActiveSeasonID()
            };
            _context.StoreWiseItems.Add(storeWiseItems);
            await _context.SaveChangesAsync();

            //Inset New Production Collection
            var dailyMaterialUsageEntity = new DailyMaterialUsage_Entity
            {
                purchase_item_id = itemId,
                store_id = storeId,
                use_date = DateTime.Now,
                use_quantity = itemQuantity,
                season_id = getActiveSeasonID()
            };
            _context.DailyMaterialUsage.Add(dailyMaterialUsageEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private int getActiveSeasonID()
        {
            var season = _context.Season.FirstOrDefault(s => s.status == true);
            return season != null ? season.season_id : 0;
        }

        [HttpGet]
        public async Task<IActionResult> GetStoreStock(int storeId, int itemId)
        {
            var totalStock = await _context.StoreWiseItems
                .Where(x => x.store_id == storeId && x.purchase_item_id == itemId)
                .SumAsync(x => (decimal?)x.stock_quantity) ?? 0;

            return Json(totalStock);
        }
    }

}

