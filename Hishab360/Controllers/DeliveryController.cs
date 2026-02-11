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
    public class DeliveryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DeliveryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Delivery.Include(s=>s.Order).Include(s => s.ProductionItem).ToListAsync());
        }


        public async Task<IActionResult> Challan(int? id)
        {

            return View();
        }
    }
}
