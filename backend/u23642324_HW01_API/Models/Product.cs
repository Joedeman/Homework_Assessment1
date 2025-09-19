using System.ComponentModel.DataAnnotations;

namespace u23642324_HW01_API.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public required string Description { get; set; }
    }
}
