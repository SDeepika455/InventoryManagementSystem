using InventoryManagementApp.Models;
namespace InventoryManagementApp.Repositories
{
    public interface IVendorRepo
    {
        IEnumerable<Vendor> GetAll();
        Vendor GetById(int id);
        void Add(Vendor vendor);
        void Update(Vendor vendor);
        void ToggleStatus(int id);
    }
}
