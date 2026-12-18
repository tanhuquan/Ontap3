using System.ComponentModel.DataAnnotations;

namespace Ontap3.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string? CategoryName { get; set; }
        public List<Product>? Products { get; set; } = new List<Product>();
    }
}
