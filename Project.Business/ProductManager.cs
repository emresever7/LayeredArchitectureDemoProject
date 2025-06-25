using Project.DataAccess;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Business
{
    public class ProductManager:IProductService
    {
        IProductDal _productDal;

        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public void Add(Product product)
        {
            if(product.ProductName == "Laptop")
            {
                throw new DuplicateProductException("Laptop ekleyemezsiniz.");
            }
            _productDal.Add(product);
        }

        public void Delete(Product product)
        {
            _productDal.Delete(product);
        }

        public List<Product> GetAll()
        {
            foreach (var product in _productDal.GetAll())
            {
                if (product.UnitsInStock == 0)
                {
                    Console.WriteLine($"**WARNING** {product.ProductName} ürünü stokta kalmamıştır.");
                }
                
                else if (product.UnitsInStock < 10)
                {
                    Console.WriteLine($"*ALERT* {product.ProductName} ürününde stok azalmıştır. Stok: {product.UnitsInStock}");
                }
            }
            return _productDal.GetAll();
        }

        public Task<List<Product>> GetAllAsync()
        {
            
            return _productDal.GetAllAsync();
        }

        public Product GetById(int id)
        {
            return _productDal.GetById(id);
        }

        public void Update(Product product)
        {
            _productDal.Update(product);
        }
    }
}
