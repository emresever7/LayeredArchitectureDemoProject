using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

public class EFProductDal : IProductDal
{
    //List<Product> _products;

    public EFProductDal()
    {
        //_products = new List<Product>()
        //{
        //    new Product{ProductId = 1, ProductName="EF Dell Laptop", QuantityPerUnit="32GB RAM", UnitPrice=10000, UnitsInStock=2},
        //    new Product{ProductId = 2, ProductName="EF Acer Laptop", QuantityPerUnit="32GB RAM", UnitPrice=10000, UnitsInStock=1},
        //    new Product{ProductId = 3, ProductName="EF HP Laptop", QuantityPerUnit="32GB RAM", UnitPrice=10000, UnitsInStock=0},
        //    new Product{ProductId = 4, ProductName="EF Mac Laptop", QuantityPerUnit="32GB RAM", UnitPrice=10000, UnitsInStock=7},
        //    new Product{ProductId = 5, ProductName="EF Asus Laptop", QuantityPerUnit="32GB RAM", UnitPrice=10000, UnitsInStock=12}
        //};
    }

    public void Add(Product product)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Products.Add(product);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Product entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Products.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Product product)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Products.Remove(context.Products.SingleOrDefault(p => p.ProductId == product.ProductId));
            context.SaveChanges();
        }
    }

    public Task DeleteAsync(Product entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = context.Products.SingleOrDefault(p => p.ProductId == entity.ProductId);
        if (toDelete != null)
        {
            context.Products.Remove(toDelete);
            return context.SaveChangesAsync();
        }

        return Task.CompletedTask;
    }

    public List<Product> GetAll()
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Products.ToList();
        }
        //Dispose
    }

    public Task<List<Product>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Products.ToListAsync();
    }

    public Product GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Products.SingleOrDefault(p => p.ProductId == id);
        }
    }

    public Task<Product> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Products.SingleOrDefaultAsync(p => p.ProductId == id);
    }

    public void Update(Product product)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var productToUpdate = context.Products.SingleOrDefault(p => p.ProductId == product.ProductId);

            productToUpdate.ProductName = product.ProductName;
            productToUpdate.UnitPrice = product.UnitPrice;
            productToUpdate.QuantityPerUnit = product.QuantityPerUnit;
            productToUpdate.UnitsInStock = product.UnitsInStock;
            productToUpdate.CategoryId = product.CategoryId;

            context.SaveChanges();
        }
    }

    public Task UpdateAsync(Product entity)
    {
        NorthwindContext context = new NorthwindContext();
        var productToUpdate = context.Products.SingleOrDefault(p => p.ProductId == entity.ProductId);
        if (productToUpdate == null)
        {
            return Task.CompletedTask;
        }

        productToUpdate.ProductName = entity.ProductName;
        productToUpdate.UnitPrice = entity.UnitPrice;
        productToUpdate.QuantityPerUnit = entity.QuantityPerUnit;
        productToUpdate.UnitsInStock = entity.UnitsInStock;
        productToUpdate.CategoryId = entity.CategoryId;

        return context.SaveChangesAsync();
    }
}
