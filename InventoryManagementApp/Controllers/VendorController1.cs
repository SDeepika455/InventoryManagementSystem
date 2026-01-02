using InventoryManagementApp.Models;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementApp.Repositories;

public class VendorController : Controller
{
    private readonly IVendorRepo _vendorRepo;

    public VendorController(IVendorRepo vendorRepo)
    {
        _vendorRepo = vendorRepo;
    }

    public IActionResult Index()
    {
        var vendors = _vendorRepo.GetAll();
        return View(vendors);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Vendor vendor)
    {
        if (!ModelState.IsValid)
            return View(vendor);

        _vendorRepo.Add(vendor);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        return View(_vendorRepo.GetById(id));
    }

    [HttpPost]
    public IActionResult Edit(Vendor vendor)
    {
        if (!ModelState.IsValid)
            return View(vendor);

        _vendorRepo.Update(vendor);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Toggle(int id)
    {
        _vendorRepo.ToggleStatus(id);
        return RedirectToAction(nameof(Index));
    }
}
