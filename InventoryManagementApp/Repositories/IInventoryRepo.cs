using InventoryManagementApp.Models;

namespace InventoryManagementApp.Repositories
{
    public interface IInventoryRepo
    {
        void StockIn(int productId, int vendorId, int quantity, string reference, string user);
        void StockOut(int productId, int quantity, string reference, string user);
        IEnumerable<StockTransaction> GetTransactions();
    }
}
