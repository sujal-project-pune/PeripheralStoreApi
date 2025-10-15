using System;
using System.ComponentModel.DataAnnotations;

namespace PeripheralStore.Api.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Required, StringLength(50)]
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be >= 0")]
        public int QuantityInStock { get; set; }

        [Range(0.0, double.MaxValue, ErrorMessage = "Price must be >= 0")]
        public decimal Price { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    }
}
