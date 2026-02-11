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
    public class PurchaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["store"] = new SelectList(_context.Store.OrderBy(s => s.id), "id", "store_name");
            ViewData["item"] = new SelectList(_context.PurchaseItem.OrderBy(i => i.item_id), "item_id", "item_name");
            ViewData["season"] = new SelectList(_context.Season.OrderBy(s => s.season_name), "season_id", "season_name");

            var purchases = await _context.Purchase
                .Include(p => p.Supplier)
                .Include(p => p.Store)
                .Include(p => p.PurchaseItem)
                .Include(p => p.Season)
                .ToListAsync();

            return View(purchases);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Purchase_Entity purchase, string supplierPhone, string supplierDetails)
        {
            purchase.supplier_id = await GetSupplierId(supplierPhone, supplierDetails);

            if (purchase.purchase_id > 0)
            {
                _context.Purchase.Update(purchase);
            }
            else
            {
                _context.Purchase.Add(purchase);
            }
            await _context.SaveChangesAsync();
            //stock update
            var item = await _context.PurchaseItem.FindAsync(purchase.purchase_item_id);
            if (item != null)
            {
                item.stock += purchase.quantity;
                _context.PurchaseItem.Update(item);
                await _context.SaveChangesAsync();
            }
            //store wise item stock Insert
            var storeWiseItems = new StoreWiseItems_Entity
            {
                purchase_item_id = purchase.purchase_item_id,
                store_id = purchase.store_id,
                stock_quantity = purchase.quantity,
                uom = purchase.uom,
                season_id = purchase.season_id
            };
            _context.StoreWiseItems.Add(storeWiseItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var purchase = await _context.Purchase.FindAsync(id);
            if (purchase != null)
            {
                _context.Purchase.Remove(purchase);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var purchase = await _context.Purchase
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseItem)
                .Include(p => p.Store)
                .Include(p => p.Season)
                .FirstOrDefaultAsync(m => m.purchase_id == id);

            if (purchase == null) return NotFound();

            return View(purchase);
        }

        [HttpGet]
        public IActionResult GetSupplierByPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return Json(new { success = false, message = "Phone number required." });

            var supplier = _context.Supplier
                .Where(c => c.phone == phone)
                .Select(c => new {
                    c.details
                })
                .FirstOrDefault();

            if (supplier == null)
                return Json(new { success = false, message = "No data found." });

            return Json(new { success = true, data = supplier });
        }
        private async Task<int> GetSupplierId(string supplierPhone, string supplierDetails)
        {
            var supplier = await _context.Supplier.FirstOrDefaultAsync(i => i.phone == supplierPhone);
            int supplierId;
            if (supplier == null)
            {
                var supplierEntity = new Supplier_Entity
                {
                    details = supplierDetails,
                    phone = supplierPhone,
                };
                _context.Supplier.Add(supplierEntity);
                await _context.SaveChangesAsync();
                supplierId = supplierEntity.id;
            }
            else
            {
                supplierId = supplier.id;
            }
            return supplierId;
        }

    }
}

