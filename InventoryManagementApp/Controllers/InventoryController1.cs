using Microsoft.AspNetCore.Mvc;
using InventoryManagementApp.Repositories;

public class InventoryController : Controller
{
    private readonly IInventoryRepo _inventoryRepo;
    private readonly IProductRepo _productRepo;
    private readonly IVendorRepo _vendorRepo;

    public InventoryController(IInventoryRepo inventoryRepo,
                               IProductRepo productRepo,
                               IVendorRepo vendorRepo)
    {
        _inventoryRepo = inventoryRepo;
        _productRepo = productRepo;
        _vendorRepo = vendorRepo;
    }

    public IActionResult StockIn()
    {
        ViewBag.Products = _productRepo.GetAll();
        ViewBag.Vendors = _vendorRepo.GetAll();
        return View();
    }

    [HttpPost]
    public IActionResult StockIn(int productId, int vendorId, int quantity, string reference)
    {
        _inventoryRepo.StockIn(productId, vendorId, quantity, reference, "Admin");
        return RedirectToAction("StockIn");
    }

    public IActionResult StockOut()
    {
        ViewBag.Products = _productRepo.GetAll();
        return View();
    }

    [HttpPost]
    public IActionResult StockOut(int productId, int quantity, string reference)
    {
        _inventoryRepo.StockOut(productId, quantity, reference, "Admin");
        return RedirectToAction("StockOut");
    }
}
