using BookStoreWeb.Data;
using BookStoreWeb.Helpers;
using BookStoreWeb.Models;
using BookStoreWeb.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BookStoreWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // ============================
        // REGISTER
        // ============================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // kiểm tra email tồn tại
            var check = _db.Users.FirstOrDefault(x => x.email == model.Email);
            if (check != null)
            {
                ViewBag.Error = "Email đã tồn tại!";
                return View(model);
            }

            // tạo user mới
            var user = new User
            {
                full_name = model.FullName,
                email = model.Email,
                password = PasswordHasher.Hash(model.Password),
                phone = model.Phone,
                role = "customer",
                
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        // ============================
        // LOGIN
        // ============================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string hashed = PasswordHasher.Hash(model.Password);

            // tìm user theo email + password
            var user = _db.Users
                .FirstOrDefault(u => u.email == model.Email && u.password == hashed);

            if (user == null)
            {
                ViewBag.Error = "Sai email hoặc mật khẩu!";
                return View(model);
            }

            // lưu session
            HttpContext.Session.SetInt32("UserId", user.user_id);
            HttpContext.Session.SetString("UserName", user.full_name);
            HttpContext.Session.SetString("UserRole", user.role);

            // chuyển hướng đúng vai trò
            if (user.role == "admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        // ============================
        // LOGOUT
        // ============================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
