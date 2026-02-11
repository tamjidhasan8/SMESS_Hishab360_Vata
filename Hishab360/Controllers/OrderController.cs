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
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int totalOrder = await _context.Order.CountAsync();
            decimal totalPaid = await _context.Order.SumAsync(o => o.paid_amount ?? 0);

            ViewBag.totalOrder = totalOrder;
            ViewBag.totalPaid = totalPaid;

            ViewData["seasons"] = new SelectList(_context.Season.OrderBy(o => o.season_id).ToList(), "season_id", "season_name");

            var orders = await _context.Order
                .Include(o => o.Customer)
                .Include(o => o.Season)
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Order_Entity order, string customerPhone, string customerDetails)
        {
            ViewData["seasons"] = new SelectList(_context.Season.OrderBy(o => o.season_id).ToList(), "season_id", "season_name");
            order.customer_id= await GetCustomerId(customerPhone, customerDetails);
            order.delivery_amount = 0;
            if (order.id > 0)
            {
                _context.Order.Update(order);
            }
            else
            {
                _context.Order.Add(order);
                
                //Inset New Production Collection
                var salesPaymentsEntity = new SalesPayments_Entity
                {
                    sales_id = order.id,
                    payment_no = "PMT-" + order.order_no,
                    payment_date = DateTime.Now,
                    payment_amount = (decimal)order.paid_amount,
                    notes = "First paymant of this order",
                };
                _context.SalesPayments.Add(salesPaymentsEntity);
                await _context.SaveChangesAsync();
            }

            await _context.SaveChangesAsync();


            
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Order.FindAsync(id);
            if (order == null) return NotFound();

            _context.Order.Remove(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Order
                .Include(o => o.Customer)
                .Include(o => o.Season)
                .FirstOrDefaultAsync(o => o.id == id);

            if (order == null) return NotFound();

            return View(order);
        }
        [HttpGet]
        public IActionResult GetCustomerByPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return Json(new { success = false, message = "Phone number required." });

            var customer = _context.Customer
                .Where(c => c.phone == phone)
                .Select(c => new {
                    c.details
                })
                .FirstOrDefault();

            if (customer == null)
                return Json(new { success = false, message = "No data found." });

            return Json(new { success = true, data = customer });
        }
        private async Task<int> GetCustomerId(string customerPhone, string customerDetails)
        {
            var customer = await _context.Customer.FirstOrDefaultAsync(i => i.phone == customerPhone);
            int customerId;
            if (customer == null)
            {
                var customerEntity = new Customer_Entity
                {
                    details = customerDetails,
                    phone = customerPhone,
                };
                _context.Customer.Add(customerEntity);
                await _context.SaveChangesAsync();
                customerId = customerEntity.id;
            }
            else
            {
                customerId = customer.id;
            }
            return customerId;
        }

        public async Task<IActionResult> Delivery(int id)
        {
            ViewData["item"] = new SelectList(_context.ProductionItem.OrderBy(s => s.item_id), "item_id", "item_name");
            var order = await _context.Order.Include(o => o.Customer).FirstOrDefaultAsync(e => e.id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delivery(DeliveryCreateViewModel model)
        {
            if (model == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var order = await _context.Order.FirstOrDefaultAsync(o => o.id == model.order_id);
            if (order == null)
            {
                return RedirectToAction(nameof(Index));
            }
            // Update order delivery amount
            order.delivery_amount = (order.delivery_amount ?? 0) + model.net_amount;
            _context.Order.Update(order);
            await _context.SaveChangesAsync();

            // Delivery no auto generate
            var delivery = new Delivery_Entity
            {
                delivery_no = model.delivery_no,
                delivery_date = model.delivery_date,
                order_id = model.order_id,
                item_id = model.item_id,
                uom = model.uom,
                unit_price = model.unit_price,
                quantity = model.quantity,
                amount = model.amount,
                gari_vara = model.gari_vara,
                gari_khoroch = model.gari_khoroch,
                gari_income = model.gari_income,
                net_amount = model.net_amount,
                remarks = model.remarks,
                season_id = getActiveSeasonID()
            };
            _context.Delivery.Add(delivery);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetProductInfo(int itemId)
        {
            var product = _context.ProductionItem.FirstOrDefault(x => x.item_id == itemId);

            if (product == null)
                return Json(new { success = false });

            
            var stock = _context.StoreWiseItems
                .Where(x => x.purchase_item_id == itemId);

            return Json(new
            {
                success = true,
                uom = product.uom
            });
        }
        private int getActiveSeasonID()
        {
            var season = _context.Season.FirstOrDefault(s => s.status == true);
            return season != null ? season.season_id : 0;
        }

        //AddPayment
        public async Task<IActionResult> Payment(int id)
        {
            var order = await _context.Order.FirstOrDefaultAsync(e => e.id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment(int orderId, decimal paymentPrice, string refarence)
        {

            var order = await _context.Order.FirstOrDefaultAsync(e => e.id == orderId);
            if (order == null) return RedirectToAction("Index");

            //update expense quantity and paid
            order.paid_amount += paymentPrice;
            _context.Order.Update(order);
            await _context.SaveChangesAsync();

            //Inset New Production Collection
            var salesPaymentsEntity = new SalesPayments_Entity
            {
                sales_id = order.id,
                payment_no = "PMT-"+ order.order_no,
                payment_date = DateTime.Now,
                payment_amount = paymentPrice,
                notes = refarence,
            };
            _context.SalesPayments.Add(salesPaymentsEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

