using System.ComponentModel.DataAnnotations;

namespace Task6_ComputerPeripherals_WebAPI.Models
{
    public class Peripheral
    {
        
        public int Id { get; set; }
        [Required( ErrorMessage = "Name is required")]
        public string Name { get; set; }
        
        public string Category { get; set; }
        [Required( ErrorMessage = "Quantity is required")]
        public int QuantityInStock { get; set; }

        [Required( ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }
        [Required( ErrorMessage = "AddedDate is required")]

        public DateTime AddedDate { get; set; }
    }
}
