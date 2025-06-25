using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

public class EFRegionDal : IRegionDal
{
    public void Add(Region entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Region.Add(entity);
            context.SaveChanges();
        }
    }

    public Task AddAsync(Region entity)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Region.AddAsync(entity).AsTask();
    }

    public void Delete(Region entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Region.Remove(context.Region.SingleOrDefault(r => r.RegionId == entity.RegionId));
            context.SaveChanges();
        }
    }

    public Task DeleteAsync(Region entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = context.Region.SingleOrDefault(r => r.RegionId == entity.RegionId);
        if (toDelete != null)
        {
            context.Region.Remove(toDelete);
            return context.SaveChangesAsync();
        }

        return Task.CompletedTask;
    }

    public List<Region> GetAll()
    {
        using(NorthwindContext context = new NorthwindContext())
        {
            return context.Region.ToList();
        }
    }

    public Task<List<Region>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Region.ToListAsync();
    }

    public Region GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Region.SingleOrDefault(r => r.RegionId == id);
        }
    }

    public Task<Region> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Region.SingleOrDefaultAsync(r => r.RegionId == id);
    }

    public void Update(Region entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var regionToUpdate = context.Region.SingleOrDefault(r => r.RegionId == entity.RegionId);
            if (regionToUpdate == null) return;
            regionToUpdate.Description = entity.Description;
            context.SaveChanges();
        }
    }

    public Task UpdateAsync(Region entity)
    {
        NorthwindContext context = new NorthwindContext();
        var regionToUpdate = context.Region.SingleOrDefault(r => r.RegionId == entity.RegionId);
        if (regionToUpdate == null) return Task.CompletedTask;
        regionToUpdate.Description = entity.Description;
        return context.SaveChangesAsync();
    }
}
