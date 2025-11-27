using System.ComponentModel.DataAnnotations;

namespace BookStoreWeb.Models
{
    public class Book
    {
        [Key]
        public int book_id { get; set; }

        public string title { get; set; } = "";
        public decimal price { get; set; }
        public int quantity { get; set; }
        public string image_url { get; set; } = "";
        public string description { get; set; } = "";

        public int? category_id { get; set; }
        public int? author_id { get; set; }
        public int? publisher_id { get; set; }

    }
}
