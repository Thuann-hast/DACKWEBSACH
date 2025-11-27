using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreWeb.Models
{
    [Table("Orders")]
    public class Orders
    {
        public int order_id { get; set; }

        public int user_id { get; set; }

        public decimal total_price { get; set; }

        public string status { get; set; }

        public DateTime created_at { get; set; }
    }
}
