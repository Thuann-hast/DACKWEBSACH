using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreWeb.Models
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]   // 👈 THÊM DÒNG NÀY
        public int order_detail_id { get; set; }

        public int order_id { get; set; }

        public int book_id { get; set; }

        public int quantity { get; set; }

        public decimal price { get; set; }
    }
}
