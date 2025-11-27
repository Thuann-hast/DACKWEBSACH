using BookStoreWeb.Models;

public class OrderDetailViewModel
{
    public Orders Order { get; set; }
    public List<OrderDetailPage> Items { get; set; }
}

public class OrderDetailPage
{
    public string title { get; set; }
    public string image_url { get; set; }
    public decimal price { get; set; }
    public int quantity { get; set; }
}
