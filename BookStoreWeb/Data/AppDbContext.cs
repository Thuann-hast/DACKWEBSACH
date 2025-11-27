using BookStoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Publisher> Publishers { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✔ Khóa chính chuẩn theo SQL
            modelBuilder.Entity<User>()
                .HasKey(u => u.user_id);

            modelBuilder.Entity<Book>()
                .HasKey(b => b.book_id);

            modelBuilder.Entity<Cart>()
                .HasKey(c => c.cart_id);

            modelBuilder.Entity<CartItem>()
                .HasKey(ci => ci.id);

            modelBuilder.Entity<Orders>()
                .HasKey(o => o.order_id);

            modelBuilder.Entity<OrderDetail>()
                .HasKey(od => od.order_detail_id);

            // ✔ Khai báo quan hệ (nếu cần)
            modelBuilder.Entity<OrderDetail>()
                .HasOne<Orders>()
                .WithMany()
                .HasForeignKey(od => od.order_id);

            modelBuilder.Entity<OrderDetail>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(od => od.book_id);

        }
    }
}
