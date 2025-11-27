using Microsoft.AspNetCore.Mvc;
using BookStoreWeb.Data;
using BookStoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;

        public CartController(AppDbContext db)
        {
            _db = db;
        }

        // ======================================
        // THÊM VÀO GIỎ HÀNG
        // ======================================
        public IActionResult AddToCart(int book_id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _db.Carts.FirstOrDefault(c => c.user_id == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    user_id = userId.Value,
                    created_at = DateTime.Now
                };

                _db.Carts.Add(cart);
                _db.SaveChanges();
            }

            var item = _db.CartItems.FirstOrDefault(i => i.cart_id == cart.cart_id && i.book_id == book_id);

            if (item == null)
            {
                item = new CartItem
                {
                    cart_id = cart.cart_id,
                    book_id = book_id,
                    quantity = 1
                };
                _db.CartItems.Add(item);
            }
            else
            {
                item.quantity++;
                _db.CartItems.Update(item);
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ======================================
        // HIỂN THỊ GIỎ HÀNG
        // ======================================
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _db.Carts.FirstOrDefault(c => c.user_id == userId);
            if (cart == null)
                return View(new List<CartItemView>());

            var items = (from ci in _db.CartItems
                         join b in _db.Books on ci.book_id equals b.book_id
                         where ci.cart_id == cart.cart_id
                         select new CartItemView
                         {
                             id = ci.id,
                             book_id = ci.book_id,
                             title = b.title,
                             image_url = b.image_url,
                             price = b.price,
                             quantity = ci.quantity
                         }).ToList();

            return View(items);
        }

        // ======================================
        // XÓA SẢN PHẨM
        // ======================================
        public IActionResult Delete(int id)
        {
            var item = _db.CartItems.Find(id);

            if (item != null)
            {
                _db.CartItems.Remove(item);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ======================================
        // TĂNG SỐ LƯỢNG
        // ======================================
        public IActionResult Increase(int id)
        {
            var item = _db.CartItems.FirstOrDefault(x => x.id == id);
            if (item != null)
            {
                item.quantity++;
                _db.CartItems.Update(item);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ======================================
        // GIẢM SỐ LƯỢNG
        // ======================================
        public IActionResult Decrease(int id)
        {
            var item = _db.CartItems.FirstOrDefault(x => x.id == id);
            if (item != null)
            {
                if (item.quantity > 1)
                {
                    item.quantity--;
                    _db.CartItems.Update(item);
                }
                else
                {
                    _db.CartItems.Remove(item);
                }

                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // =======================================================
        // 🔥🔥 THANH TOÁN 1 SẢN PHẨM (MUA NGAY)
        // =======================================================
        public IActionResult CheckoutOne(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            // JOIN để lấy giá sản phẩm
            var item = (from ci in _db.CartItems
                        join b in _db.Books on ci.book_id equals b.book_id
                        where ci.id == id
                        select new
                        {
                            ci.id,
                            ci.book_id,
                            ci.quantity,
                            price = b.price
                        }).FirstOrDefault();

            if (item == null)
                return RedirectToAction("Index");

            // Tạo đơn hàng
            var order = new Orders
            {
                user_id = userId.Value,
                total_price = item.price * item.quantity,
                status = "đang xử lý",
                created_at = DateTime.Now
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            // Tạo chi tiết đơn
            var detail = new OrderDetail
            {
                order_id = order.order_id,
                book_id = item.book_id,
                quantity = item.quantity,
                price = item.price
            };

            _db.OrderDetails.Add(detail);

            // Xóa item khỏi giỏ
            var removeItem = _db.CartItems.Find(item.id);
            _db.CartItems.Remove(removeItem);
            _db.SaveChanges();

            return RedirectToAction("Detail", "Order", new { id = order.order_id });
        }

        
        // 🔥🔥 THANH TOÁN TOÀN BỘ GIỎ HÀNG
        // ======================================
        [HttpPost]
        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _db.Carts.FirstOrDefault(c => c.user_id == userId);
            if (cart == null)
                return RedirectToAction("Index");

            // 👉 Include Book để có giá
            var cartItems = _db.CartItems
                                .Include(ci => ci.Book)
                                .Where(ci => ci.cart_id == cart.cart_id)
                                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            // 👉 tính tổng
            decimal total = cartItems.Sum(i => i.quantity * i.Book.price);

            // 👉 tạo đơn hàng
            var order = new Orders
            {
                user_id = userId.Value,
                total_price = total,
                status = "đang xử lý",
                created_at = DateTime.Now
            };

            _db.Orders.Add(order);
            _db.SaveChanges(); // lấy order_id

            // 👉 thêm chi tiết đơn hàng
            foreach (var item in cartItems)
            {
                var detail = new OrderDetail
                {
                    order_id = order.order_id,
                    book_id = item.book_id,
                    quantity = item.quantity,
                    price = item.Book.price
                };

                _db.OrderDetails.Add(detail);

                // 👉 cập nhật tồn kho
                item.Book.quantity -= item.quantity;
                _db.Books.Update(item.Book);
            }

            // 👉 xóa giỏ hàng
            _db.CartItems.RemoveRange(cartItems);
            _db.Carts.Remove(cart);

            _db.SaveChanges();

            return RedirectToAction("Detail", "Order", new { id = order.order_id });
        }

    }

    // ======================================
    // VIEW MODEL
    // ======================================
    public class CartItemView
    {
        public int id { get; set; }
        public int book_id { get; set; }
        public string title { get; set; }
        public string image_url { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
    }
}
