using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public LeaveController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Employee: Apply Leave - GET
        [Authorize(Roles = "Employee")]
        public IActionResult Apply() => View();

        // Employee: Apply Leave - POST
        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Apply(LeaveModel leave)
        {
            if (!ModelState.IsValid) return View(leave);

            var user = await _userManager.GetUserAsync(User);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

            leave.EmployeeId = employee.EmployeeId;
            leave.Status = "Pending";
            leave.CreatedDate = DateTime.Now;

            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyLeaves");
        }

        // Employee: View Own Leaves
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MyLeaves()
        {
            var user = await _userManager.GetUserAsync(User);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

            var leaves = await _context.Leaves
                .Where(l => l.EmployeeId == employee.EmployeeId)
                .ToListAsync();

            return View(leaves);
        }

        // Employee: Edit Leave (Only Pending)
        [Authorize(Roles = "Employee")]
        public IActionResult Edit(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave == null || leave.Status != "Pending") return NotFound();
            return View(leave);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public IActionResult Edit(LeaveModel leave)
        {
            if (!ModelState.IsValid) return View(leave);

            var existing = _context.Leaves.Find(leave.LeaveId);
            if (existing == null || existing.Status != "Pending") return NotFound();

            existing.LeaveType = leave.LeaveType;
            existing.StartDate = leave.StartDate;
            existing.EndDate = leave.EndDate;
            existing.Reason = leave.Reason;

            _context.SaveChanges();
            return RedirectToAction("MyLeaves");
        }

        // Employee: Cancel Leave
        [Authorize(Roles = "Employee")]
        public IActionResult Cancel(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null && leave.Status == "Pending")
            {
                _context.Leaves.Remove(leave);
                _context.SaveChanges();
            }
            return RedirectToAction("MyLeaves");
        }

        // Admin: View All Leaves
        [Authorize(Roles = "Admin")]
        public IActionResult AllLeaves()
        {
            var leaves = _context.Leaves.Include(l => l.Employee).ToList();
            return View(leaves);
        }

        // Admin: Approve Leave
        [Authorize(Roles = "Admin")]
        public IActionResult Approve(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction("AllLeaves");
        }

        // Admin: Reject Leave
        [Authorize(Roles = "Admin")]
        public IActionResult Reject(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction("AllLeaves");
        }
    }
}
