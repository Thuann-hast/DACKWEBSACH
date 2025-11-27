using System.ComponentModel.DataAnnotations;

namespace BookStoreWeb.Models
{
    public class Publisher
    {
        [Key]                         
        public int publisher_id { get; set; }

        public string publisher_name { get; set; } = "";
    }
}
