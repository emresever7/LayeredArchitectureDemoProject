using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

internal class EFSupplierDal : ISupplierDal
{
    public void Add(Supplier entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Suppliers.Add(entity);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Supplier entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Suppliers.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Supplier entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Suppliers.Remove(context.Suppliers.SingleOrDefault(s => s.SupplierId == entity.SupplierId));
            context.SaveChanges();
        }
    }

    public async Task DeleteAsync(Supplier entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = await context.Suppliers.SingleOrDefaultAsync(s => s.SupplierId == entity.SupplierId);
        if (toDelete != null)
        {
            context.Suppliers.Remove(toDelete);
            await context.SaveChangesAsync();
        }
    }

    public List<Supplier> GetAll()
    {
       using(NorthwindContext context = new NorthwindContext())
        {
            return context.Suppliers.ToList();
        }
    }

    public Task<List<Supplier>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Suppliers.ToListAsync();
    }

    public Supplier GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Suppliers.SingleOrDefault(s => s.SupplierId == id);
        }
    }

    public Task<Supplier> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Suppliers.SingleOrDefaultAsync(s => s.SupplierId == id);
    }

    public void Update(Supplier entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var supplierToUpdate = context.Suppliers.SingleOrDefault(s => s.SupplierId == entity.SupplierId);
            if (supplierToUpdate == null) return;

            supplierToUpdate.CompanyName = entity.CompanyName;
            supplierToUpdate.ContactName = entity.ContactName;
            supplierToUpdate.ContactTitle = entity.ContactTitle;
            supplierToUpdate.Address = entity.Address;
            supplierToUpdate.City = entity.City;
            supplierToUpdate.Region = entity.Region;
            supplierToUpdate.PostalCode = entity.PostalCode;
            supplierToUpdate.Country = entity.Country;
            supplierToUpdate.Phone = entity.Phone;
            supplierToUpdate.Fax = entity.Fax;
            supplierToUpdate.HomePage = entity.HomePage;

            context.SaveChanges();
        }
    }

    public async Task UpdateAsync(Supplier entity)
    {
        NorthwindContext context = new NorthwindContext();
        var supplierToUpdate = await context.Suppliers.SingleOrDefaultAsync(s => s.SupplierId == entity.SupplierId);
        if (supplierToUpdate == null) return;

        supplierToUpdate.CompanyName = entity.CompanyName;
        supplierToUpdate.ContactName = entity.ContactName;
        supplierToUpdate.ContactTitle = entity.ContactTitle;
        supplierToUpdate.Address = entity.Address;
        supplierToUpdate.City = entity.City;
        supplierToUpdate.Region = entity.Region;
        supplierToUpdate.PostalCode = entity.PostalCode;
        supplierToUpdate.Country = entity.Country;
        supplierToUpdate.Phone = entity.Phone;
        supplierToUpdate.Fax = entity.Fax;
        supplierToUpdate.HomePage = entity.HomePage;

        await context.SaveChangesAsync();
    }
}
