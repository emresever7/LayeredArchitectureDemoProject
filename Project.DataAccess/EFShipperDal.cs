using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

public class EFShipperDal : IShipperDal
{
    public void Add(Shipper entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Shippers.Add(entity);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Shipper entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Shippers.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Shipper entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Shippers.Remove(context.Shippers.SingleOrDefault(s => s.ShipperId == entity.ShipperId));
            context.SaveChanges();
        }
    }

    public async Task DeleteAsync(Shipper entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = await context.Shippers.SingleOrDefaultAsync(s => s.ShipperId == entity.ShipperId);
        if (toDelete != null)
        {
            context.Shippers.Remove(toDelete);
            await context.SaveChangesAsync();
        }
    }

    public List<Shipper> GetAll()
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Shippers.ToList();
        }
    }

    public Task<List<Shipper>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Shippers.ToListAsync();
    }

    public Shipper GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Shippers.SingleOrDefault(s => s.ShipperId == id);
        }
    }

    public Task<Shipper> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Shippers.SingleOrDefaultAsync(s => s.ShipperId == id);
    }

    public void Update(Shipper entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var shipperToUpdate = context.Shippers.SingleOrDefault(s => s.ShipperId == entity.ShipperId);
            if (shipperToUpdate == null) return;
            shipperToUpdate.CompanyName = entity.CompanyName;
            shipperToUpdate.Phone = entity.Phone;
            context.SaveChanges();
        }
    }

    public async Task UpdateAsync(Shipper entity)
    {
        NorthwindContext context = new NorthwindContext();
        var shipperToUpdate = await context.Shippers.SingleOrDefaultAsync(s => s.ShipperId == entity.ShipperId);
        if (shipperToUpdate == null) return;
        shipperToUpdate.CompanyName = entity.CompanyName;
        shipperToUpdate.Phone = entity.Phone;
        await context.SaveChangesAsync();
    }
}
