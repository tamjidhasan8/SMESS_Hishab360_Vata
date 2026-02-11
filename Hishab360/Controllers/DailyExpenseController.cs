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
using System;
using Microsoft.AspNetCore.Authorization;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class DailyExpenseController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DailyExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.DailyExpense.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DailyExpense_Entity expense)
        {
           if (expense.id > 0)
            {
                _context.DailyExpense.Update(expense);
            }
            else
            {
                _context.DailyExpense.Add(expense);
            }
            await _context.SaveChangesAsync();

            
            
            var expenses = await _context.DailyExpense.ToListAsync();
            //return View(expenses);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            var expenses = await _context.DailyExpense.FindAsync(id);
            _context.DailyExpense.Remove(expenses);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        public static string GenerateWarrantyNo()
        {
            Random random = new Random();
            int randomNumber = random.Next(100000, 999999); // Generates a 6-digit number
            return randomNumber.ToString();
        }
    }
}
