using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;

namespace BookStoreWeb.Controllers
{
    public class AdminAuthorController : Controller
    {
        private readonly AppDbContext _db;

        public AdminAuthorController(AppDbContext db)
        {
            _db = db;
        }

        // ========================
        // DANH SÁCH TÁC GIẢ
        // ========================
        public IActionResult Index()
        {
            var authors = _db.Authors.ToList();
            return View(authors);
        }

        // ========================
        // THÊM TÁC GIẢ
        // ========================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author model)
        {
            if (ModelState.IsValid)
            {
                _db.Authors.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========================
        // SỬA TÁC GIẢ
        // ========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var author = _db.Authors.Find(id);
            if (author == null) return NotFound();

            return View(author);
        }

        [HttpPost]
        public IActionResult Edit(Author model)
        {
            if (ModelState.IsValid)
            {
                _db.Authors.Update(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // ========================
        // XÓA TÁC GIẢ
        // ========================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var author = _db.Authors.Find(id);
            if (author == null) return NotFound();

            return View(author);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var author = _db.Authors.Find(id);
            if (author != null)
            {
                _db.Authors.Remove(author);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
