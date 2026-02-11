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
using System.Web.WebPages;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class SalesPaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SalesPaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.SalesPayments.Include(s=>s.Sales).ToListAsync());
        }


        public async Task<IActionResult> Receipt(int? id)
        {
            var companyinfo = _context.Company.FirstOrDefault();
            ViewBag.company = companyinfo;
            var salesPayments = await _context.SalesPayments.FindAsync(id);
            var sales = await _context.Order.FindAsync(salesPayments.sales_id);
            var Customer = await _context.Customer.FindAsync(sales.customer_id);
            ViewBag.Sales = sales.order_no;
            ViewBag.Customer = Customer.details;
            ViewBag.CustomerPhone = Customer.phone;
            return View(salesPayments);
        }
    }
}
