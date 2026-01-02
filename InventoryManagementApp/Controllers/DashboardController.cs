using InventoryManagementApp.Data;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementApp.Data;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalProducts = _context.Products.Count();
        ViewBag.TotalVendors = _context.Vendors.Count();
        ViewBag.LowStock = _context.Products.Count(p => p.CurrentStock <= p.ReorderLevel);
        return View();
    }
}
