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
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using Microsoft.AspNetCore.Authorization;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class ProductionExpenseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductionExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var expenses = await _context.ProductionExpense.ToListAsync();

            decimal totalAmount = expenses.Sum(e => e.amount);
            decimal totalPaid = expenses.Sum(e => e.paid);
            decimal totalDue = totalAmount - totalPaid;

            ViewBag.totalAmount = totalAmount;
            ViewBag.totalPaid = totalPaid;
            ViewBag.totalDue = totalDue;

            return View(expenses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProductionExpense_Entity expense)
        {
            if (expense.production_expense_id > 0)
            {
                _context.ProductionExpense.Update(expense);
            }
            else
            {
                _context.ProductionExpense.Add(expense);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var expense = await _context.ProductionExpense.FindAsync(id);
            if (expense != null)
            {
                _context.ProductionExpense.Remove(expense);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var expense = await _context.ProductionExpense.FirstOrDefaultAsync(e => e.production_expense_id == id);
            if (expense == null) return NotFound();

            return View(expense);
        }

        //AddProduction
        public async Task<IActionResult> AddProduction(int id)
        {
            var expense = await _context.ProductionExpense.FirstOrDefaultAsync(e => e.production_expense_id == id);
            if (expense == null) return NotFound();

            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduction(int expenseId, string uom, decimal itemUnitPrice, decimal itemQuantity, decimal earnPrice)
        {

            var expense = await _context.ProductionExpense.FirstOrDefaultAsync(e => e.production_expense_id == expenseId);
            if (expense == null) return RedirectToAction("Index");

            //update expense quantity and paid
            expense.quantity += itemQuantity;
            expense.amount += earnPrice;
            _context.ProductionExpense.Update(expense);
            await _context.SaveChangesAsync();

            //Inset New Production Collection
            var productionCollectionEntity = new ProductionCollection_Entity
            {
                production_expense_id = expense.production_expense_id,
                uom = uom,
                unit_price = itemUnitPrice,
                quantity = itemQuantity,
                total_price = earnPrice,
                season_id = getActiveSeasonID(),
                collection_date = DateTime.Now
            };
            _context.ProductionCollection.Add(productionCollectionEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        //AddPayment
        public async Task<IActionResult> AddPayment(int id)
        {
            var expense = await _context.ProductionExpense.FirstOrDefaultAsync(e => e.production_expense_id == id);
            if (expense == null) return NotFound();

            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPayment(int expenseId, decimal paymentPrice)
        {

            var expense = await _context.ProductionExpense.FirstOrDefaultAsync(e => e.production_expense_id == expenseId);
            if (expense == null) return RedirectToAction("Index");

            //update expense quantity and paid
            expense.paid += paymentPrice;
            _context.ProductionExpense.Update(expense);
            await _context.SaveChangesAsync();

            //Inset New Production Collection
            var productionExpensePaymentEntity = new ProductionExpensePayment_Entity
            {
                production_expense_id = expense.production_expense_id,
                payment_date = DateTime.Now,
                amount = paymentPrice,
                season_id = getActiveSeasonID()
            };
            _context.ProductionExpensePayment.Add(productionExpensePaymentEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private int getActiveSeasonID()
        {
            var season = _context.Season.FirstOrDefault(s => s.status == true);
            return season != null ? season.season_id : 0;
        }
    }
}
