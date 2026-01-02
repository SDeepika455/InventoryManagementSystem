using InventoryManagementApp.Data;
using InventoryManagementApp.Models;
namespace InventoryManagementApp.Repositories.IvendorRepo;

public class VendorRepo : IVendorRepo
{
    private readonly AppDbContext _context;
    public VendorRepo(AppDbContext context)
    {
        _context = context;
    }
    public IEnumerable<Vendor> GetAll()
    {
        return _context.Vendors.ToList();
    }
    public Vendor GetById(int id)
    {
        return _context.Vendors.Find(id);
    }
    public void Add(Vendor vendor)
    {
        vendor.IsActive = true;
        _context.Vendors.Add(vendor);
        _context.SaveChanges();
    }
    public void  Update(Vendor vendor)
    {
        _context.Vendors.Update(vendor);
        _context.SaveChanges();
    }
    public void ToggleStatus(int id)
    {
        var vendor = _context.Vendors.Find(id);
        if (vendor != null)
        {
            vendor.IsActive = !vendor.IsActive;
            _context.SaveChanges();
        }
    }
}

