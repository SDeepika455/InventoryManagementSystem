using InventoryManagementApp.Data;
using InventoryManagementApp.Models;

namespace InventoryManagementApp.Repositories
{
    public class InventoryRepo:IInventoryRepo
    {
        private readonly AppDbContext _context;
        public InventoryRepo(AppDbContext context)
        {
            _context = context;
        }
        public void StockIn(int productId, int vendorId, int quantity, string reference, string user)
        {
            var product = _context.Products.Find(productId);
            var vendor= _context.Products.Find(vendorId);
            if (product == null || vendor == null || !vendor.IsActive || quantity <= 0)
                throw new Exception("Invalid stock in operation");
            var transaction = new StockTransaction
            {
                ProductId = productId,
                VendorId = vendorId,
                Quantity = quantity,
                TransactionType = "IN",
                ReferenceNo = reference,
                TransactionDate = DateTime.Now,
                CreatedBy = user
            };
            product.CurrentStock += quantity;
            _context.StockTransactions.Add(transaction);
            _context.SaveChanges();
        }
        public void StockOut(int productId, int quantity, string reference, string user)
        {
            var product = _context.Products.Find(productId);
            if (product == null || quantity <= 0 || product.CurrentStock < quantity)
                throw new Exception("Invalid Stock Out operation");
            var transaction = new StockTransaction
            {
                ProductId = productId,
                Quantity = quantity,
                TransactionType = "OUT",
                ReferenceNo = reference,
                TransactionDate = DateTime.Now,
                CreatedBy = user
            };
            product.CurrentStock -= quantity;
            _context.StockTransactions.Add(transaction);
            _context.SaveChanges();
        }
        public IEnumerable<StockTransaction> GetTransactions()
        {
            return _context.StockTransactions
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }
    }
}
