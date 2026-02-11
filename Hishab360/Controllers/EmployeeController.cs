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
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var employee = await _context.Employee.ToListAsync();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Employee_Entity model, string requestType)
        {
            if (model.id > 0)
            {
                var existingEmployee = await _context.Employee.FindAsync(model.id);
                if (existingEmployee == null)
                {
                    return NotFound();
                }

                if (requestType == "update")
                {
                    existingEmployee.employee_no = model.employee_no;
                    existingEmployee.name = model.name;
                    existingEmployee.designation = model.designation;
                    existingEmployee.department = model.department;
                    existingEmployee.father = model.father;
                    existingEmployee.nid = model.nid;
                    existingEmployee.phone = model.phone;
                    existingEmployee.address = model.address;
                    existingEmployee.salary = model.salary;
                    existingEmployee.status = model.status;
                    existingEmployee.notes = model.notes;
                }
                else if (requestType == "advance")
                {
                    existingEmployee.paid += model.paid;
                    existingEmployee.notes = model.notes;
                }
                else if (requestType == "payment")
                {
                    existingEmployee.attend = model.attend;
                    existingEmployee.payable = model.payable;
                    existingEmployee.total_paid_no_month += 1;
                    existingEmployee.total_salary_paid += model.payable;
                    existingEmployee.last_salary_date = DateTime.Now;
                    existingEmployee.paid = existingEmployee.paid > model.payable
                                            ? existingEmployee.paid - model.payable
                                            : 0;
                    existingEmployee.notes = model.notes;
                }
            }
            else
            {
                _context.Employee.Add(model);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }

}

