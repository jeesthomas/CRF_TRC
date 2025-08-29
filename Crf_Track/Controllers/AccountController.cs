using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Crf_Track.Data;
using Crf_Track.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Tasks;
using System;

namespace Crf_Track.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login Page
        public IActionResult Login()
        {
            ModelState.Clear();
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string EmpCode, string Password)
        {
            if (!int.TryParse(EmpCode, out int empCodeInt))
            {
                ViewBag.ErrorMessage = "Invalid Employee Code format.";
                return View();
            }

            // Check for admin login
            if (empCodeInt == 0 && Password == "ADMIN@7345")
            {
                HttpContext.Session.SetInt32("EmpCode", 0);
                HttpContext.Session.SetString("UserName", "ADMIN");
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Index", "Home");
            }

            if (empCodeInt <= 0 || string.IsNullOrEmpty(Password))
            {
                ViewBag.ErrorMessage = "Employee Code and Password are required.";
                return View();
            }

            var user = await _context.CRF_USERLOGINs
                        .FirstOrDefaultAsync(u => u.EmpCode == empCodeInt && u.EmpPassword == Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("EmpCode", user.EmpCode);
                HttpContext.Session.SetString("UserName", user.EmpName);
                HttpContext.Session.SetString("UserRole", user.EmpRole);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid Employee Code or Password.";
                return View();
            }
        }

        // GET: Add User page
        public IActionResult AddUser()
        {
            return View();
        }

        // POST: Add User
        [HttpPost]
        public async Task<IActionResult> AddUser(CRF_USERLOGIN model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.CRF_USERLOGINs
                    .FirstOrDefaultAsync(u => u.EmpCode == model.EmpCode);
                if (existingUser != null)
                {
                    ViewBag.ErrorMessage = "An employee with this code already exists.";
                    return View(model);
                }
                _context.CRF_USERLOGINs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("UserList");
            }
            return View(model);
        }

        // GET: User List (for admin)
        public IActionResult UserList()
        {
            var users = _context.CRF_USERLOGINs.ToList();
            return View(users);
        }

        // GET: SearchUser - Search by employee code
        public IActionResult SearchUser(int empCode)
        {
            var users = _context.CRF_USERLOGINs.Where(u => u.EmpCode == empCode).ToList();
            return View("UserList", users);
        }

        // POST: DeleteUser - Delete a user by employee code
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.CRF_USERLOGINs.FindAsync(id);
            if (user != null)
            {
                _context.CRF_USERLOGINs.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("UserList");
        }

        // GET: Profile page
        public IActionResult Profile()
        {
            return View();
        }

        // GET: Change Password (traditional view)
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Traditional Change Password (form submission)
        [HttpPost]
        public async Task<IActionResult> ChangePassword(CRF_USERLOGIN model)
        {
            int? empCode = HttpContext.Session.GetInt32("EmpCode");
            if (empCode == null)
            {
                ViewBag.ErrorMessage = "User is not logged in.";
                return View(model);
            }
            var user = await _context.CRF_USERLOGINs.FirstOrDefaultAsync(u => u.EmpCode == empCode.Value);
            if (user == null)
            {
                ViewBag.ErrorMessage = "User not found.";
                return View(model);
            }
            if (model.EmpPassword == user.EmpPassword)
            {
                ViewBag.ErrorMessage = "New password cannot be the same as the current password.";
                return View(model);
            }
            if (model.EmpPassword != null && model.EmpPassword.Length <= 20)
            {
                user.EmpPassword = model.EmpPassword;
                _context.CRF_USERLOGINs.Update(user);
                await _context.SaveChangesAsync();
                ViewBag.SuccessMessage = "Password changed successfully.";
            }
            else
            {
                ViewBag.ErrorMessage = "Password must be 20 characters or less.";
            }
            return View();
        }

        // POST: AJAX Change Password endpoint
        [HttpPost]
        public async Task<IActionResult> ProfileChangePassword([FromBody] JsonElement data)
        {
            if (!data.TryGetProperty("newPassword", out JsonElement newPasswordElement))
            {
                return Json(new { success = false, message = "New password not provided." });
            }
            string newPassword = newPasswordElement.GetString();
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return Json(new { success = false, message = "Invalid new password." });
            }
            if (newPassword.Length > 20)
            {
                return Json(new { success = false, message = "Password must be 20 characters or less." });
            }

            int? empCode = HttpContext.Session.GetInt32("EmpCode");
            if (empCode == null)
            {
                return Json(new { success = false, message = "User is not logged in." });
            }

            var user = await _context.CRF_USERLOGINs.FirstOrDefaultAsync(u => u.EmpCode == empCode.Value);
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            // Check if the new password is the same as the current one
            if (user.EmpPassword == newPassword)
            {
                return Json(new { success = false, message = "New password cannot be the same as the current password." });
            }

            user.EmpPassword = newPassword;
            try
            {
                _context.CRF_USERLOGINs.Update(user);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Password changed successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error updating password: " + ex.Message });
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // Access Denied page for unauthorized users
        public IActionResult AccessDenied()
        {
            ViewData["Title"] = "Access Denied";
            return View();
        }
    }
}
