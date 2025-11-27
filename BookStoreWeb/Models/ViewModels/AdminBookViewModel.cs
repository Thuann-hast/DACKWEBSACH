namespace BookStoreWeb.Models.ViewModels
{
    public class AdminBookViewModel
    {
        public int book_id { get; set; }
        public string title { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
        public string image_url { get; set; }

        public string category_name { get; set; }
        public string author_name { get; set; }
        public string publisher_name { get; set; }
    }
}
