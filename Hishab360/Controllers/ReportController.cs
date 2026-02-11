/* Automatic Refactored Controller by Tamjid AI */

using System;
using System.Linq;
using System.Threading.Tasks;
using Hishab360.DTO.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Data;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Default page
        public IActionResult Index()
        {
            return View();
        }

        // Report Filter Page
        public IActionResult Filter()
        {
            return View();
        }

        // Generate Report by Date Range + Report Type
        [HttpPost]
        public async Task<IActionResult> GenerateReport(DateTime? startDate, DateTime? endDate, string reportType)
        {
            var sDate = startDate ?? DateTime.Today;
            var eDate = endDate ?? DateTime.Today;

            var model = new ReportResultVM
            {
                ReportType = reportType ?? "",
                StartDate = sDate,
                EndDate = eDate
            };

            switch (model.ReportType)
            {
                case "DailyMaterial":
                    model.DailyMaterials = await _context.DailyMaterialUsage
                        .Include(x => x.Season)
                        .Include(x => x.Store)
                        .Include(x => x.PurchaseItem)
                        .Where(x => x.use_date >= sDate && x.use_date <= eDate)
                        .ToListAsync();
                    break;

                case "DailyExpense":
                    model.DailyExpenses = await _context.DailyExpense
                        .Where(x => x.expense_date >= sDate && x.expense_date <= eDate)
                        .ToListAsync();
                    break;

                case "HajiraExpense":
                    model.HajiraExpenses = await _context.HajiraExpense
                        .Where(x => x.expense_date >= sDate && x.expense_date <= eDate)
                        .ToListAsync();
                    break;

                case "GovtExpense":
                    model.GovtExpenses = await _context.GovtExpense
                        .Where(x => x.expense_date >= sDate && x.expense_date <= eDate)
                        .ToListAsync();
                    break;

                case "OrderReport":
                    model.Orders = await _context.Order
                        .Include(o => o.Customer)
                        .Include(o => o.Season)
                        .Include(o => o.Deliveries).ThenInclude(d => d.ProductionItem)
                        .Include(o => o.SalesPayments)
                        .Where(o => o.order_date >= sDate && o.order_date <= eDate)
                        .ToListAsync();
                    break;

                case "PurchaseReport":
                    model.Purchases = await _context.Purchase
                        .Include(p => p.Season)
                        .Include(p => p.Supplier)
                        .Include(p => p.Store)
                        .Include(p => p.PurchaseItem)
                        .Where(p => p.purchase_date >= sDate && p.purchase_date <= eDate)
                        .ToListAsync();
                    break;

                default:
                    break;
            }

            return View("ReportResult", model);
        }

        // ========== Season Wise Purchase Filter ==========
        [HttpGet]
        public IActionResult SeasonWisePurchaseFilter()
        {
            ViewData["Seasons"] = _context.Season.ToList();
            ViewData["Stores"] = _context.Store.ToList();
            ViewData["Items"] = _context.PurchaseItem.ToList();
            ViewData["Suppliers"] = _context.Supplier.ToList();

            return View();
        }

        // ========== Season Wise Purchase Report ==========
        [HttpGet]
        public async Task<IActionResult> SeasonWisePurchaseReport(
            int? seasonId,
            int? storeId,
            int? itemId,
            int? supplierId,
            DateTime? startDate,
            DateTime? endDate)
        {
            var query = _context.Purchase
                .Include(p => p.Season)
                .Include(p => p.Store)
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseItem)
                .AsQueryable();

            if (seasonId.HasValue)
                query = query.Where(p => p.season_id == seasonId.Value);

            if (storeId.HasValue)
                query = query.Where(p => p.store_id == storeId.Value);

            if (itemId.HasValue)
                query = query.Where(p => p.purchase_item_id == itemId.Value);

            if (supplierId.HasValue)
                query = query.Where(p => p.supplier_id == supplierId.Value);

            if (startDate.HasValue)
                query = query.Where(p => p.purchase_date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(p => p.purchase_date <= endDate.Value.Date.AddDays(1).AddSeconds(-1));

            var result = await query
                .OrderByDescending(p => p.purchase_date)
                .ToListAsync();

            ViewData["Seasons"] = _context.Season.ToList();
            ViewData["Stores"] = _context.Store.ToList();
            ViewData["Items"] = _context.PurchaseItem.ToList();
            ViewData["Suppliers"] = _context.Supplier.ToList();

            return View(result);
        }
    }

    // ================= ViewModel for ReportResult =================
    public class ReportResultVM
    {
        public string ReportType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public List<DailyMaterialUsage_Entity> DailyMaterials { get; set; } = new();
        public List<DailyExpense_Entity> DailyExpenses { get; set; } = new();
        public List<HajiraExpense_Entity> HajiraExpenses { get; set; } = new();
        public List<GovtExpense_Entity> GovtExpenses { get; set; } = new();

        public List<Purchase_Entity> Purchases { get; set; } = new();
        public List<Order_Entity> Orders { get; set; } = new();
    }
}
