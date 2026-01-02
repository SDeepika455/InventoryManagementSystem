using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApp.Models
{
    public class Vendor
    {
        [Key]
        public int VendorId {  get; set; }
        [Required]
        public string VendorName {  get; set; }
        [Required]
        public string ContactNo {  get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public bool IsActive {  get; set; }
    }
}
