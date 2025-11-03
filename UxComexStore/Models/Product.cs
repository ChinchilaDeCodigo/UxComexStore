using System.ComponentModel.DataAnnotations;

namespace UxComexStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Field required")]
        [StringLength(255, ErrorMessage = "Maximum 255 characters allowed")]
        public string Name { get; set; }

        [StringLength(255, ErrorMessage = "Maximum 255 characters allowed")]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between {1} and {2}")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 999, ErrorMessage = "Stock must be between {1} and {2}")]
        public int Stock { get; set; }


        public bool IsValid() 
        { 
            return !string.IsNullOrWhiteSpace(Name) && (Price >= 0.01m && Price <= 9999.99m) && (Stock >= 1 && Stock <= 999);
        }
    }
}
