using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;
using System.Linq;
using BookStoreWeb.Models.ViewModels;

namespace BookStoreWeb.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        // =======================
        // DASHBOARD
        // =======================
        public IActionResult Index()
        {
            ViewBag.TotalBooks = _db.Books.Count();
            ViewBag.TotalOrders = _db.Orders.Count();
            ViewBag.TotalUsers = _db.Users.Count();
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.Authors = _db.Authors.ToList();
            ViewBag.Publishers = _db.Publishers.ToList();

            return View();
        }

        // =======================
        // DANH SÁCH SÁCH
        // =======================
        public IActionResult Books()
        {
            var books = (from b in _db.Books
                         join c in _db.Categories on b.category_id equals c.category_id
                         join a in _db.Authors on b.author_id equals a.author_id
                         join p in _db.Publishers on b.publisher_id equals p.publisher_id
                         select new AdminBookViewModel
                         {
                             book_id = b.book_id,
                             title = b.title,
                             price = b.price,
                             quantity = b.quantity,
                             image_url = b.image_url,
                             category_name = c.category_name,
                             author_name = a.author_name,
                             publisher_name = p.publisher_name
                         }).ToList();

            return View(books);
        }


        // =======================
        // THÊM SÁCH
        // =======================
        public IActionResult CreateBook()
        {
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.Authors = _db.Authors.ToList();
            ViewBag.Publishers = _db.Publishers.ToList();
            return View();
        }


        [HttpPost]
        [HttpPost]
        public IActionResult CreateBook(Book model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Authors = _db.Authors.ToList();
                ViewBag.Publishers = _db.Publishers.ToList();
                return View(model);
            }

            _db.Books.Add(model);
            _db.SaveChanges();
            return RedirectToAction("Books");
        }


        // =======================
        // SỬA SÁCH
        // =======================
        public IActionResult EditBook(int id)
        {
            var book = _db.Books.Find(id);

            if (book == null)
                return NotFound();

            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.Authors = _db.Authors.ToList();
            ViewBag.Publishers = _db.Publishers.ToList();

            return View(book);
        }


        [HttpPost]
        [HttpPost]
        public IActionResult EditBook(Book model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Authors = _db.Authors.ToList();
                ViewBag.Publishers = _db.Publishers.ToList();
                return View(model);
            }

            _db.Books.Update(model);
            _db.SaveChanges();

            return RedirectToAction("Books");
        }


        // =======================
        // TRANG XÁC NHẬN XÓA SÁCH
        // =======================
        public IActionResult DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
                return NotFound();

            return View(book);
        }

        // =======================
        // XÓA SÁCH THỰC SỰ
        // =======================
        [HttpPost]
        public IActionResult DeleteBookConfirmed(int id)
        {
            var book = _db.Books.Find(id);

            if (book != null)
            {
                _db.Books.Remove(book);
                _db.SaveChanges();
            }

            return RedirectToAction("Books");
        }
    }
}
