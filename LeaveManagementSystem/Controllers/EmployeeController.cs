using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List all employees
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // Create Employee - GET
        public IActionResult Create() => View();

        // Create Employee - POST
        [HttpPost]
        public IActionResult Create(EmployeeModel employee)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate CNIC/Email
                if (_context.Employees.Any(e => e.CNIC == employee.CNIC || e.Email == employee.Email))
                {
                    ModelState.AddModelError("", "CNIC or Email already exists.");
                    return View(employee);
                }

                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // Edit Employee - GET
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // Edit Employee - POST
        [HttpPost]
        public IActionResult Edit(EmployeeModel employee)
        {
            if (ModelState.IsValid)
            {
                var existing = _context.Employees.Find(employee.EmployeeId);
                if (existing == null) return NotFound();

                existing.Department = employee.Department;
                existing.Designation = employee.Designation;
                existing.IsActive = employee.IsActive;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // Activate/Deactivate Employee
        public IActionResult ToggleStatus(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                employee.IsActive = !employee.IsActive;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
