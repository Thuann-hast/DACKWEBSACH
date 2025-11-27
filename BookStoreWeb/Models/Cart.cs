using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreWeb.Models
{
    [Table("Cart")]
    public class Cart
    {
        [Key]
        public int cart_id { get; set; }

        public int user_id { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;
    }
}
