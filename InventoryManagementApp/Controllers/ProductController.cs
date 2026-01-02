using Microsoft.AspNetCore.Mvc;
using InventoryManagementApp.Models;
using InventoryManagementApp.Repositories;

namespace InventoryManagementApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepo _productRepo;
        public ProductController(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }

        public IActionResult Index()
        {
            var products = _productRepo.GetAll();
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if(!ModelState.IsValid)
                return View(product);
            _productRepo.Add(product);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var product = _productRepo.GetById(id);
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if(!ModelState.IsValid)
                return View(product);
            _productRepo.Update(product);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            _productRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
