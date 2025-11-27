using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreWeb.Models
{
    [Table("CartItems")]
    public class CartItem
    {
        [Key]
        public int id { get; set; }

        public int cart_id { get; set; }

        public int book_id { get; set; }

        public int quantity { get; set; }

        // 🔥 Navigation Property đúng chuẩn
        [ForeignKey("book_id")]
        public Book Book { get; set; }
    }
}
