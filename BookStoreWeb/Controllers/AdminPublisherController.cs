using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;

namespace BookStoreWeb.Controllers
{
    public class AdminPublisherController : Controller
    {
        private readonly AppDbContext _db;

        public AdminPublisherController(AppDbContext db)
        {
            _db = db;
        }

        // =======================
        // DANH SÁCH NHÀ XUẤT BẢN
        // =======================
        public IActionResult Index()
        {
            var publishers = _db.Publishers.ToList();
            return View(publishers);
        }

        // =======================
        // THÊM NHÀ XUẤT BẢN
        // =======================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Publisher model)
        {
            if (ModelState.IsValid)
            {
                _db.Publishers.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // =======================
        // SỬA NHÀ XUẤT BẢN
        // =======================
        public IActionResult Edit(int id)
        {
            var pub = _db.Publishers.Find(id);
            if (pub == null) return NotFound();
            return View(pub);
        }

        [HttpPost]
        public IActionResult Edit(Publisher model)
        {
            if (ModelState.IsValid)
            {
                _db.Publishers.Update(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // =======================
        // XÓA NHÀ XUẤT BẢN
        // =======================
        public IActionResult Delete(int id)
        {
            var pub = _db.Publishers.Find(id);
            if (pub == null) return NotFound();
            return View(pub);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var pub = _db.Publishers.Find(id);
            if (pub != null)
            {
                _db.Publishers.Remove(pub);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
