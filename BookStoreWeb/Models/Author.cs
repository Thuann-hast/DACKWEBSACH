using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreWeb.Models
{
    [Table("Authors")]
    public class Author
    {
        [Key]
        public int author_id { get; set; }

        [Required]
        public string author_name { get; set; }
    }
}
