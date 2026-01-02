using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId {  get; set; }
        [Required]
        public string ProductCode {  get; set; }
        [Required]
        public string ProductName { get; set; }
        public string Category { get; set; }
        [Range(0,1000000)]
        public int CurrentStock {  get; set; }
        [Range(0,1000000)]
        public int ReorderLevel {  get; set; }
        public bool IsActive {  get; set; }
        public DateTime CreatedDate {  get; set; }

    }
}
