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
    public class ProductionItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductionItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int totalItem = await _context.ProductionItem.CountAsync();
            ViewBag.totalItem = totalItem;

            return View(await _context.ProductionItem.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProductionItem_Entity item)
        {
            if (item.item_id > 0)
            {
                _context.ProductionItem.Update(item);
            }
            else
            {
                _context.ProductionItem.Add(item);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var item = await _context.ProductionItem.FindAsync(id);
            if (item != null)
            {
                _context.ProductionItem.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.ProductionItem.FirstOrDefaultAsync(m => m.item_id == id);
            if (item == null) return NotFound();

            return View(item);
        }
        //AddPayment
        public async Task<IActionResult> AddProductQuantity(int id)
        {
            var item = await _context.ProductionItem.FirstOrDefaultAsync(e => e.item_id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProductQuantity(int itemId, decimal itemQuantity)
        {

            var item = await _context.ProductionItem.FirstOrDefaultAsync(e => e.item_id == itemId);
            if (item == null) return RedirectToAction("Index");

            //update expense quantity and paid
            item.stock += itemQuantity;
            _context.ProductionItem.Update(item);
            await _context.SaveChangesAsync();

            //Inset New Production Collection
            var addProductionItemHistoryEntity = new AddProductionItemHistory_Entity
            {
                item_id = itemId,
                add_date = DateTime.Now,
                add_quantity = itemQuantity,
                season_id = getActiveSeasonID()
            };
            _context.AddProductionItemHistory.Add(addProductionItemHistoryEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private int getActiveSeasonID()
        {
            var season = _context.Season.FirstOrDefault(s => s.status == true);
            return season != null ? season.season_id : 0;
        }
        [HttpGet]
        public IActionResult GetProductInfo(int toProductId)
        {
            var product = _context.ProductionItem.FirstOrDefault(x => x.item_id == toProductId);

            if (product == null)
                return Json(new { success = false });

            // ধরলাম StoreWiseItems থেকে stock বের করতে হবে
            var stock = _context.StoreWiseItems
                .Where(x => x.purchase_item_id == toProductId)
                .Sum(x => x.stock_quantity);

            return Json(new
            {
                success = true,
                uom = product.uom,
                stock = stock
            });
        }
        public async Task<IActionResult> ConvertProduct(int id)
        {
            ViewData["products"] = new SelectList(_context.ProductionItem.OrderBy(s => s.item_id), "item_id", "item_name");
            var item = await _context.ProductionItem.FirstOrDefaultAsync(e => e.item_id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConvertProduct(int toProductId, int itemId, decimal useQuantity, decimal convertQuantity, decimal convartCost)
        {
            var item = await _context.ProductionItem.FirstOrDefaultAsync(e => e.item_id == itemId);
            if (item == null) return RedirectToAction("Index");

            //update expense quantity and paid
            item.stock -= useQuantity;
            _context.ProductionItem.Update(item);
            await _context.SaveChangesAsync();

            var toItem = await _context.ProductionItem.FirstOrDefaultAsync(e => e.item_id == toProductId);
            if (toItem == null) return RedirectToAction("Index");

            //update expense quantity and paid
            toItem.stock += convertQuantity;
            _context.ProductionItem.Update(toItem);
            await _context.SaveChangesAsync();


            var productConvertHistoryEntity = new ProductConvertHistory_Entity
            {
                from_item_id = itemId,
                use_quantity = useQuantity,
                to_item_id = toProductId,
                convert_quantity = convertQuantity,
                convert_date = DateTime.Now,
                season_id = getActiveSeasonID()
            };
            _context.ProductConvertHistory.Add(productConvertHistoryEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }

}

