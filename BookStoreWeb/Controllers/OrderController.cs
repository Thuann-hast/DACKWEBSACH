using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreWeb.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _db;

        public OrderController(AppDbContext db)
        {
            _db = db;
        }

        // =============================
        // TRANG "ĐƠN HÀNG CỦA TÔI"
        // =============================
        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var orders = _db.Orders
                .Where(o => o.user_id == userId)
                .OrderByDescending(o => o.created_at)
                .ToList();

            return View(orders);
        }


        // =============================
        // TRANG CHI TIẾT ĐƠN HÀNG
        // =============================
        public IActionResult Detail(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            // Lấy đơn hàng đúng của user
            var order = _db.Orders
                .FirstOrDefault(o => o.order_id == id && o.user_id == userId);

            if (order == null)
                return NotFound();

            // Lấy danh sách sản phẩm của đơn hàng
            var details = _db.OrderDetails
                .Where(d => d.order_id == id)
                .Join(_db.Books,
                      d => d.book_id,
                      b => b.book_id,
                      (d, b) => new OrderDetailView
                      {
                          title = b.title,
                          image_url = b.image_url,
                          price = d.price,
                          quantity = d.quantity
                      })
                .ToList();

            // Gom dữ liệu cho View
            var viewModel = new OrderDetailPage
            {
                Order = order,
                Items = details
            };

            return View(viewModel);
        }
    }



    // ============================================================
    // VIEW MODEL
    // ============================================================
    public class OrderDetailView
    {
        public string title { get; set; }
        public string image_url { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
    }

    public class OrderDetailPage
    {
        public Orders Order { get; set; }
        public List<OrderDetailView> Items { get; set; }
    }
}
