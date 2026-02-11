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
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customer.ToListAsync();
            return View(customers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Customer_Entity model)
        {
            if (model.id > 0)
            {
                _context.Customer.Update(model);
            }
            else
            {
                _context.Customer.Add(model);
            }

            await _context.SaveChangesAsync();
            var customers = await _context.Customer.ToListAsync();
            //return View(customers);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customer.FindAsync(id);
            if (customer != null)
            {
                _context.Customer.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }

}

