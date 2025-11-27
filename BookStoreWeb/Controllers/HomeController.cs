using System.Diagnostics;
using BookStoreWeb.Models;
using BookStoreWeb.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BookStoreWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;  // thêm db

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;   // gán db
        }

        // ===========================
        // TRANG HOME
        // ===========================
        public IActionResult Index()
        {
            var books = _db.Books.ToList();   // l?y danh sách sách
            return View(books);               // tr? v? view + danh sách
        }

        // ===========================
        // TRANG XEM CHI TI?T SÁCH
        // ===========================
        public IActionResult Detail(int id)
        {
            var book = _db.Books.FirstOrDefault(x => x.book_id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // ===========================
        public IActionResult Privacy()
        {
            return View();
        }

        // ===========================
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
