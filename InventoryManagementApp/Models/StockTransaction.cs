using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApp.Models
{
    public class StockTransaction
    {
        [Key]
        public int TransactionId {  get; set; }
        public int ProductId {  get; set; }
        public int? VendorId { get; set; }
        public int Quantity { get; set; }
        public string TransactionType {  get; set; }
        public string ReferenceNo {  get; set; }
        public DateTime TransactionDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
