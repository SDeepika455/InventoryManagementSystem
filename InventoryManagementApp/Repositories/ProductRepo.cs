using InventoryManagementApp.Data;
using InventoryManagementApp.Models;
using static InventoryManagementApp.Repositories.IProductRepo;

namespace InventoryManagementApp.Repositories
{
    public class ProductRepo:IProductRepo
    {
            private readonly AppDbContext _context;

            public ProductRepo(AppDbContext context)
            {
                _context = context;
            }

            public IEnumerable<Product> GetAll()
            {
                return _context.Products.Where(p => p.IsActive).ToList();
            }

            public Product GetById(int id)
            {
                return _context.Products.Find(id);
            }
            public void Add(Product product)
            {
                product.CreatedDate = DateTime.Now;
                product.IsActive = true;
                _context.Products.Add(product);
                _context.SaveChanges();
            }

            public void Update(Product product)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
            }

            public void Delete(int id)
            {
                var product = _context.Products.Find(id);
                if (product != null)
                {
                    product.IsActive = false;
                    _context.SaveChanges();
                }
            }

    }
}
