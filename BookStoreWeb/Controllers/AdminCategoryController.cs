using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;

namespace BookStoreWeb.Controllers
{
    public class AdminCategoryController : Controller
    {
        private readonly AppDbContext _db;

        public AdminCategoryController(AppDbContext db)
        {
            _db = db;
        }

        // =======================
        // DANH SÁCH DANH MỤC
        // =======================
        public IActionResult Index()
        {
            var categories = _db.Categories.ToList();
            return View(categories);
        }

        // =======================
        // THÊM DANH MỤC
        // =======================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category model)
        {
            if (ModelState.IsValid)
            {
                _db.Categories.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // =======================
        // SỬA DANH MỤC
        // =======================
        public IActionResult Edit(int id)
        {
            var cat = _db.Categories.Find(id);
            if (cat == null)
                return NotFound();

            return View(cat);
        }

        [HttpPost]
        public IActionResult Edit(Category model)
        {
            if (ModelState.IsValid)
            {
                _db.Categories.Update(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // =======================
        // XÓA (XÁC NHẬN)
        // =======================
        public IActionResult Delete(int id)
        {
            var cat = _db.Categories.Find(id);
            if (cat == null)
                return NotFound();

            return View(cat);
        }

        // =======================
        // XÓA THỰC SỰ
        // =======================
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var cat = _db.Categories.Find(id);
            if (cat != null)
            {
                _db.Categories.Remove(cat);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
