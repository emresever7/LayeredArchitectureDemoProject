using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

internal class EFTerritoryDal : ITerritoryDal
{
    public void Add(Territory entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Territories.Add(entity);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Territory entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Territories.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Territory entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Territories.Remove(context.Territories.SingleOrDefault(t => t.TerritoryId == entity.TerritoryId));
            context.SaveChanges();
        }
    }

    public async Task DeleteAsync(Territory entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = await context.Territories.SingleOrDefaultAsync(t => t.TerritoryId == entity.TerritoryId);
        if (toDelete != null)
        {
            context.Territories.Remove(toDelete);
            await context.SaveChangesAsync();
        }
    }

    public List<Territory> GetAll()
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Territories.ToList();
        }
    }

    public Task<List<Territory>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Territories.ToListAsync();
    }

    public Territory GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Territories.SingleOrDefault(t => t.TerritoryId == id.ToString());
        }
    }

    public Task<Territory> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Territories.SingleOrDefaultAsync(t => t.TerritoryId == id.ToString());
    }

    public void Update(Territory entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var territoryToUpdate = context.Territories.SingleOrDefault(t => t.TerritoryId == entity.TerritoryId);
            if (territoryToUpdate == null) return;
            territoryToUpdate.TerritoryDescription = entity.TerritoryDescription;
            territoryToUpdate.RegionId = entity.RegionId;
            context.SaveChanges();
        }
    }

    public async Task UpdateAsync(Territory entity)
    {
        NorthwindContext context = new NorthwindContext();
        var territoryToUpdate = await context.Territories.SingleOrDefaultAsync(t => t.TerritoryId == entity.TerritoryId);
        if (territoryToUpdate == null) return;
        territoryToUpdate.TerritoryDescription = entity.TerritoryDescription;
        territoryToUpdate.RegionId = entity.RegionId;
        await context.SaveChangesAsync();
    }
}
